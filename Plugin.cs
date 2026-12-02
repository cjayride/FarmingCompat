using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace Cjayride.FarmingCompat
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("org.bepinex.plugins.farming", BepInDependency.DependencyFlags.SoftDependency)]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "cjayride.FarmingCompat";
        public const string PluginName = "FarmingCompat";
        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            Type pickableHelper = AccessTools.TypeByName("Farming.MassHarvest+HarvestNearbyPickables");
            if (pickableHelper == null)
            {
                Logger.LogWarning("[FarmingCompat] Farming.MassHarvest+HarvestNearbyPickables not found; skip.");
                return;
            }

            MethodInfo method = AccessTools.Method(pickableHelper, "isFarmingPickable");
            if (method == null)
            {
                Logger.LogWarning("[FarmingCompat] isFarmingPickable not found; skip.");
                return;
            }

            new Harmony(PluginGuid).Patch(method, prefix: new HarmonyMethod(typeof(FarmingPickableGuard), nameof(FarmingPickableGuard.Prefix)));
            Logger.LogInfo("[FarmingCompat] Patched Farming isFarmingPickable (null ZDO guard).");
        }
    }

    internal static class FarmingPickableGuard
    {
        public static bool Prefix(Pickable pickable, ref bool __result)
        {
            if (pickable == null || pickable.m_nview == null)
            {
                __result = false;
                return false;
            }

            if (pickable.m_nview.GetZDO() == null)
            {
                __result = false;
                return false;
            }

            return true;
        }
    }
}
