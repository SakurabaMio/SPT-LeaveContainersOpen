using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;
using EFT.UI;
using HarmonyLib;
using Il2CppInterop.Runtime;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace LeaveContainersOpen
{
    internal static class ContainerHelpers
    {
        internal static bool IsAirdropContainer(LootableContainer container)
        {
            return container != null && container.GetComponentInParent<AirdropSynchronizableObject>() != null;
        }
    }

    internal sealed class ContainerOpenPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(InteractionContextHelper),
                nameof(InteractionContextHelper.OnContainerOpen),
                new[]
                {
                    typeof(GamePlayerOwner),
                    typeof(Il2CppSystem.Action),
                    typeof(LootableContainer),
                    typeof(float)
                });
        }

        [PatchPrefix]
        public static void Prefix(GamePlayerOwner owner, ref Il2CppSystem.Action callback, LootableContainer lootableContainer)
        {
            try
            {
                if (Plugin.Enabled == null || !Plugin.Enabled.Value)
                    return;

                if (owner == null || callback == null)
                    return;

                if (Plugin.ExcludeAirdrops != null && Plugin.ExcludeAirdrops.Value && ContainerHelpers.IsAirdropContainer(lootableContainer))
                    return;

                Il2CppSystem.Action originalCallback = callback;
                callback = new Action(() => HandleContainerClosed(owner, originalCallback));
            }
            catch (Exception ex)
            {
                Plugin.LogError("ContainerOpenPatch.Prefix failed: " + ex);
            }
        }

        private static void HandleContainerClosed(GamePlayerOwner owner, Il2CppSystem.Action originalCallback)
        {
            try
            {
                if (Plugin.Enabled == null || !Plugin.Enabled.Value)
                {
                    if (originalCallback != null)
                        originalCallback.Invoke();
                    return;
                }

                if (owner == null)
                    return;

                Player player = owner.Player;
                if (player == null)
                    return;

                MovementContext movementContext = player.MovementContext;
                if (movementContext == null)
                    return;

                // Vanilla closes the container AND restores LevelOnApproachStart in the same callback.
                // Skip closing the container while preserving (or clearing) the saved approach pose level.
                // Do not fall back to closing if DoorState is still Interacting; let the open animation
                // finish naturally, or let the 5s stuck recovery reset it to Shut if truly stuck.
                if (movementContext.LevelOnApproachStart > 0f)
                {
                    if (Plugin.RestorePoseAfterLooting != null && Plugin.RestorePoseAfterLooting.Value)
                    {
                        movementContext.SetPoseLevel(movementContext.LevelOnApproachStart, false);
                    }
                    movementContext.LevelOnApproachStart = -1f;
                }
            }
            catch (Exception ex)
            {
                Plugin.LogError("HandleContainerClosed failed: " + ex);
            }
        }
    }

    internal sealed class ContainerMenuPatch : ModulePatch
    {
        private const float StuckTimeoutSeconds = 5.0f;

        private static LootableContainer _stuckCandidate;
        private static GamePlayerOwner _stuckOwner;
        private static float _stuckFirstSeenTime;

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(InteractionContextHelper),
                nameof(InteractionContextHelper.GetAvailableActions),
                new[]
                {
                    typeof(GamePlayerOwner),
                    typeof(LootableContainer)
                });
        }

        [PatchPrefix]
        public static void Prefix(GamePlayerOwner owner, LootableContainer container)
        {
            try
            {
                if (Plugin.Enabled == null || !Plugin.Enabled.Value)
                {
                    ClearCandidate();
                    return;
                }

                if (container == null || container.DoorState != EDoorState.Interacting)
                {
                    if (container != null && container == _stuckCandidate)
                        ClearCandidate();
                    return;
                }

                float now = Time.unscaledTime;
                if (_stuckCandidate != container)
                {
                    _stuckCandidate = container;
                    _stuckOwner = owner;
                    _stuckFirstSeenTime = now;
                    return;
                }

                if (now - _stuckFirstSeenTime >= StuckTimeoutSeconds)
                {
                    RecoverStuckContainer(owner, container, false);
                }
            }
            catch (Exception ex)
            {
                ClearCandidate();
                Plugin.LogError("ContainerMenuPatch.Prefix failed: " + ex);
            }
        }

        [PatchPostfix]
        public static void Postfix(ref AvailableInteractionState __result, GamePlayerOwner owner, LootableContainer container)
        {
            try
            {
                if (Plugin.Enabled == null || !Plugin.Enabled.Value)
                    return;

                if (__result == null || __result.Actions == null || owner == null || container == null)
                    return;

                if (container.DoorState != EDoorState.Open)
                    return;

                if (Plugin.ExcludeAirdrops != null && Plugin.ExcludeAirdrops.Value && ContainerHelpers.IsAirdropContainer(container))
                    return;

                // Directly open the loot UI without calling ExecuteInteraction(Open),
                // avoiding EFT's LootableContainer ProgressTime bug that can stick DoorState at Interacting.
                InteractionAction searchAction = new InteractionAction
                {
                    Name = "Search",
                    Disabled = !container.Operatable,
                    Action = new Action(() => SearchOpenContainer(owner, container))
                };

                __result.Actions.Insert(0, searchAction);
            }
            catch (Exception ex)
            {
                Plugin.LogError("ContainerMenuPatch.Postfix failed: " + ex);
            }
        }

        internal static void ResetState()
        {
            ClearCandidate();
        }

        internal static void TickStuckRecovery()
        {
            if (_stuckCandidate == null)
                return;

            try
            {
                if (Plugin.Enabled == null || !Plugin.Enabled.Value)
                {
                    ClearCandidate();
                    return;
                }

                if (_stuckCandidate.DoorState != EDoorState.Interacting)
                {
                    ClearCandidate();
                    return;
                }

                if (Time.unscaledTime - _stuckFirstSeenTime < StuckTimeoutSeconds)
                    return;

                RecoverStuckContainer(_stuckOwner, _stuckCandidate, true);
            }
            catch (Exception ex)
            {
                ClearCandidate();
                Plugin.LogError("TickStuckRecovery failed: " + ex);
            }
        }

        private static void SearchOpenContainer(GamePlayerOwner owner, LootableContainer container)
        {
            try
            {
                if (owner == null || container == null)
                    return;

                Player player = owner.Player;
                if (player == null)
                    return;

                ItemController itemOwner = container.ItemOwner;
                if (itemOwner == null)
                {
                    Plugin.LogError(container.name + " has no item owner");
                    return;
                }

                IItemOwner lootOwner = itemOwner.TryCast<IItemOwner>();
                if (lootOwner == null)
                {
                    Plugin.LogError(container.name + " item owner does not implement IItemOwner");
                    return;
                }

                Callback interactCallback = DelegateSupport.ConvertDelegate<Callback>(new Action<IResult>(result =>
                {
                    try
                    {
                        if (result != null && result.Failed)
                        {
                            Plugin.LogError(result.Error);
                            return;
                        }

                        CompoundItem rootItem = itemOwner.RootItem as CompoundItem;
                        if (rootItem == null)
                            return;

                        Il2CppSystem.Action noOpCallback = new Action(() => { });
                        owner.ShowInventoryScreenLoot(rootItem, noOpCallback, false);

                        IStatisticsManager stats = player.StatisticsManager;
                        if (stats != null)
                        {
                            stats.OnInteractWithLootContainer(rootItem);
                        }
                    }
                    catch (Exception ex)
                    {
                        Plugin.LogError("SearchOpenContainer callback failed: " + ex);
                    }
                }));

                player.SaveInteractionRayInfo();
                player.Interact(lootOwner, interactCallback);
            }
            catch (Exception ex)
            {
                Plugin.LogError("SearchOpenContainer failed: " + ex);
            }
        }

        private static void RecoverStuckContainer(GamePlayerOwner owner, LootableContainer container, bool refreshCast)
        {
            ClearCandidate();

            if (container == null || container.DoorState != EDoorState.Interacting)
                return;

            container.DoorState = EDoorState.Shut;
            Plugin.LogInfo("Recovered container stuck in Interacting state -> Shut: " + container.Id);

            if (refreshCast && owner != null && owner.Player != null)
            {
                owner.Player.UpdateInteractionCast();
            }
        }

        private static void ClearCandidate()
        {
            _stuckCandidate = null;
            _stuckOwner = null;
            _stuckFirstSeenTime = 0f;
        }
    }
}
