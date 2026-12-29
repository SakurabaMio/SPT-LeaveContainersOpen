using System;
using System.Reflection;
using EFT;
using EFT.Interactive;
using EFT.SynchronizableObjects;
using EFT.UI;
using HarmonyLib;
using UnityEngine;

namespace LeaveContainersOpen
{
    internal static class Patches
    {
        private const float StuckTimeoutSeconds = 5.0f;

        private static LootableContainer _stuckCandidate;
        private static GamePlayerOwner _stuckOwner;
        private static float _stuckFirstSeenTime;

        internal static void Install(Harmony harmony)
        {
            MethodInfo onContainerOpen = AccessTools.DeclaredMethod(
                typeof(InteractionContextHelper),
                "OnContainerOpen",
                new[]
                {
                    typeof(GamePlayerOwner),
                    typeof(Action),
                    typeof(LootableContainer),
                    typeof(float)
                });

            if (onContainerOpen == null)
                throw new MissingMethodException(typeof(InteractionContextHelper).FullName, "OnContainerOpen");

            MethodInfo getContainerActions = AccessTools.DeclaredMethod(
                typeof(InteractionContextHelper),
                "GetAvailableActions",
                new[]
                {
                    typeof(GamePlayerOwner),
                    typeof(LootableContainer)
                });

            if (getContainerActions == null)
                throw new MissingMethodException(typeof(InteractionContextHelper).FullName, "GetAvailableActions(GamePlayerOwner, LootableContainer)");

            harmony.Patch(
                onContainerOpen,
                prefix: new HarmonyMethod(typeof(Patches), "BeforeContainerOpen"));

            harmony.Patch(
                getContainerActions,
                prefix: new HarmonyMethod(typeof(Patches), "BeforeGetContainerActions"),
                postfix: new HarmonyMethod(typeof(Patches), "AfterGetContainerActions"));
        }

        internal static void InstallBotLoot(Harmony harmony)
        {
            try
            {
                MethodInfo interact = AccessTools.DeclaredMethod(typeof(BotLootOpener), "Interact",
                    new[] { typeof(LootableContainer), typeof(EInteractionType) });
                if (interact == null)
                    throw new MissingMethodException(typeof(BotLootOpener).FullName, "Interact");

                harmony.Patch(interact, prefix: new HarmonyMethod(typeof(Patches), "BeforeBotInteract"));
            }
            catch (Exception ex)
            {
                Plugin.LogWarning("Could not patch BotLootOpener.Interact: " + ex);
            }
        }

        internal static void InstallOrbitLoot(Harmony harmony, Assembly orbit)
        {
            try
            {
                // Dormant bots can close containers directly, bypassing BotLootOpener.
                Type type = orbit.GetType("Orbit.Looting.LootContainerInteraction", true);
                MethodInfo close = AccessTools.DeclaredMethod(type, "Close",
                    new[] { typeof(BotOwner), typeof(LootableContainer), typeof(bool) });
                if (close == null)
                    throw new MissingMethodException(type.FullName, "Close");

                harmony.Patch(close, prefix: new HarmonyMethod(typeof(Patches), "BeforeOrbitClose"));
            }
            catch (Exception ex)
            {
                Plugin.LogWarning("Could not patch ORBIT container closing: " + ex);
            }
        }

        private static bool BeforeBotInteract(LootableContainer __0, EInteractionType __1)
        {
            return __1 != EInteractionType.Close || AllowBotClose(__0);
        }

        private static bool BeforeOrbitClose(LootableContainer __1)
        {
            return AllowBotClose(__1);
        }

        private static bool AllowBotClose(LootableContainer container)
        {
            try
            {
                if (Plugin.Enabled == null || !Plugin.Enabled.Value || !Plugin.KeepBotContainersOpen.Value)
                    return true;

                return container == null || container.DoorState != EDoorState.Open || IsExcluded(container);
            }
            catch (Exception ex)
            {
                Plugin.LogWarning("Could not check bot loot container: " + ex.Message);
                return true;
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

        private static void BeforeContainerOpen(GamePlayerOwner owner, ref Action callback, LootableContainer lootableContainer)
        {
            try
            {
                if (Plugin.Enabled == null || !Plugin.Enabled.Value)
                    return;

                if (owner == null || callback == null)
                    return;

                if (IsExcluded(lootableContainer))
                    return;

                Action originalCallback = callback;
                callback = new CloseInventoryHandler(owner, originalCallback).Handle;
            }
            catch (Exception ex)
            {
                Plugin.LogError("BeforeContainerOpen failed: " + ex);
            }
        }

        private static void BeforeGetContainerActions(GamePlayerOwner owner, LootableContainer container)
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
                Plugin.LogError("BeforeGetContainerActions failed: " + ex);
            }
        }

        private static void AfterGetContainerActions(AvailableInteractionState __result, GamePlayerOwner owner, LootableContainer container)
        {
            try
            {
                if (Plugin.Enabled == null || !Plugin.Enabled.Value || __result == null || __result.Actions == null)
                    return;
                if (owner == null || container == null || container.DoorState != EDoorState.Open || IsExcluded(container))
                    return;

                __result.Actions.Insert(0, new InteractionAction
                {
                    Name = "Search",
                    Disabled = !container.Operatable,
                    Action = () => SearchOpenContainer(owner, container)
                });
            }
            catch (Exception ex)
            {
                Plugin.LogError("AfterGetContainerActions failed: " + ex);
            }
        }

        private static void SearchOpenContainer(GamePlayerOwner owner, LootableContainer container)
        {
            try
            {
                if (owner == null || container == null || container.DoorState != EDoorState.Open || !container.Operatable)
                    return;
                Player player = owner.Player;
                if (player == null || container.ItemOwner == null)
                    return;

                // Prepare grouped loot panels without starting another physical open interaction.
                float distance = Vector3.Distance(player.Transform.position, container.transform.position);
                player.SaveInteractionRayInfo();
                InteractionContextHelper.OnContainerOpen(owner, delegate { }, container, distance);
            }
            catch (Exception ex)
            {
                Plugin.LogError("SearchOpenContainer failed: " + ex);
            }
        }

        private static bool IsExcluded(LootableContainer container)
        {
            return Plugin.ExcludeAirdrops.Value && container != null &&
                container.GetComponentInParent<AirdropSynchronizableObject>() != null;
        }

        private static void RecoverStuckContainer(GamePlayerOwner owner, LootableContainer container, bool refreshCast)
        {
            ClearCandidate();

            if (container == null || container.DoorState != EDoorState.Interacting || IsExcluded(container))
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

        private sealed class CloseInventoryHandler
        {
            private readonly GamePlayerOwner _owner;
            private readonly Action _originalCallback;

            internal CloseInventoryHandler(GamePlayerOwner owner, Action originalCallback)
            {
                _owner = owner;
                _originalCallback = originalCallback;
            }

            internal void Handle()
            {
                try
                {
                    if (Plugin.Enabled == null || !Plugin.Enabled.Value)
                    {
                        if (_originalCallback != null)
                            _originalCallback();
                        return;
                    }

                    if (_owner == null)
                        return;

                    Player player = _owner.Player;
                    if (player == null)
                        return;

                    MovementContext movementContext = player.MovementContext;
                    if (movementContext == null)
                        return;

                    // Vanilla closes the container AND restores LevelOnApproachStart in the same callback.
                    // Skip closing the container while preserving (or clearing) the saved approach pose level.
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
                    Plugin.LogError("CloseInventoryHandler.Handle failed: " + ex);
                }
            }
        }
    }
}
