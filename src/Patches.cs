using System;
using System.Reflection;
using EFT;
using EFT.Interactive;
using HarmonyLib;

namespace LeaveContainersOpen
{
    internal static class Patches
    {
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

            harmony.Patch(
                onContainerOpen,
                prefix: new HarmonyMethod(typeof(Patches), "BeforeContainerOpen"));
        }

        private static void BeforeContainerOpen(GamePlayerOwner owner, ref Action callback)
        {
            try
            {
                if (Plugin.Enabled == null || !Plugin.Enabled.Value)
                    return;

                if (owner == null || callback == null)
                    return;

                Action originalCallback = callback;
                callback = new CloseInventoryHandler(owner, originalCallback).Handle;
            }
            catch (Exception ex)
            {
                Plugin.LogError("BeforeContainerOpen failed: " + ex);
            }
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
