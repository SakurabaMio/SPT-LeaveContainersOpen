using System;
using System.Reflection;
using EFT;
using EFT.Interactive;
using EFT.SynchronizableObjects;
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
                prefix: new HarmonyMethod(typeof(Patches), "BeforeGetContainerActions"));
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

                if (Plugin.ExcludeAirdrops != null && Plugin.ExcludeAirdrops.Value && IsAirdropContainer(lootableContainer))
                    return;

                Action originalCallback = callback;
                callback = new CloseInventoryHandler(owner, lootableContainer, originalCallback).Handle;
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

        private static bool IsAirdropContainer(LootableContainer container)
        {
            return container != null && container.GetComponentInParent<AirdropSynchronizableObject>() != null;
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

        private sealed class CloseInventoryHandler
        {
            private readonly GamePlayerOwner _owner;
            private readonly LootableContainer _container;
            private readonly Action _originalCallback;

            internal CloseInventoryHandler(GamePlayerOwner owner, LootableContainer container, Action originalCallback)
            {
                _owner = owner;
                _container = container;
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

                    // If the container is still stuck in Interacting when exiting inventory,
                    // fall back to vanilla close callback so both local and Fika peers reset to Shut.
                    if (_container != null && _container.DoorState == EDoorState.Interacting)
                    {
                        Plugin.LogWarning("Container still in Interacting state on inventory close; falling back to vanilla close: " + _container.Id);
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
