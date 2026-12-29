using System;
using System.Reflection;
using EFT;
using EFT.Interactive;
using SPTushonka.Reflection.Patching;

namespace LeaveContainersOpen
{
    internal sealed class BotLootPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(BotLootOpener).GetMethod(nameof(BotLootOpener.Interact),
                new[] { typeof(LootableContainer), typeof(EInteractionType) });
        }

        [PatchPrefix]
        public static bool Prefix(LootableContainer __0, EInteractionType __1)
        {
            return __1 != EInteractionType.Close || AllowClose(__0);
        }

        internal static bool AllowClose(LootableContainer container)
        {
            if (Plugin.Enabled?.Value != true || Plugin.KeepBotContainersOpen?.Value != true)
                return true;

            try
            {
                // Allow cleanup of incomplete interactions when a bot cancels looting.
                if (container == null || container.DoorState != EDoorState.Open)
                    return true;

                if (Plugin.ExcludeAirdrops.Value && ContainerHelpers.IsAirdropContainer(container))
                    return true;

                return false;
            }
            catch (Exception ex)
            {
                Plugin.LogWarning("Could not check bot loot container: " + ex.Message);
                return true;
            }
        }
    }

    // ORBIT can bypass BotLootOpener for dormant bots and close the container directly.
    internal sealed class OrbitLootPatch(Assembly orbit) : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            Type type = orbit.GetType("Orbit.Looting.LootContainerInteraction", throwOnError: true);
            return type.GetMethod("Close", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
                null, new[] { typeof(BotOwner), typeof(LootableContainer), typeof(bool) }, null)
                ?? throw new MissingMethodException(type.FullName, "Close");
        }

        [PatchPrefix]
        public static bool Prefix(LootableContainer __1)
        {
            return BotLootPatch.AllowClose(__1);
        }
    }
}
