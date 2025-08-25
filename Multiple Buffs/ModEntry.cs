using HarmonyLib;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;

namespace Multiple_Buffs
{
    public class ModEntry : Mod
    {
        internal static IMonitor IMonitor;
        internal static IModHelper IHelper;
        internal static IManifest IManifest;



        public override void Entry(IModHelper helper)
        {
            IMonitor = Monitor;
            IHelper = helper;
            IManifest = ModManifest;
            helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
            helper.Events.GameLoop.DayStarted += this.OnDayStarted;
        }

        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            var harmony = new Harmony(IManifest.UniqueID);
            HarmonyPatch.Apply(harmony);
        }
    
        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            BuffTracker.EffectsDictionary.Clear();
        }
    }
}
