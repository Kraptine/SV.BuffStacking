using StardewValley.Buffs;
using HarmonyLib;
using StardewValley.Buildings;
using StardewValley.Minigames;
using StardewValley.Triggers;
using StardewValley;
using StardewValley.GameData.Buffs;
using StardewModdingAPI;
using System.Security.Cryptography.X509Certificates;
using System.Collections.Generic;
using StardewValley.Menus;
using StardewModdingAPI.Framework.ModLoading.Rewriters.StardewValley_1_6;
using System.Reflection;

namespace Multiple_Buffs
{
    internal class HarmonyPatch
    {
        private static readonly IMonitor Monitor = ModEntry.IMonitor;

        internal static void Apply(Harmony harmony)
        {
            // Apply patches here
            harmony.Patch(
                original: AccessTools.DeclaredMethod(typeof(BuffManager), nameof(BuffManager.Apply)),
                prefix: new HarmonyMethod(typeof(HarmonyPatch), nameof(BuffManager_Apply_Prefix))
                );
            harmony.Patch(
                original: AccessTools.DeclaredMethod(typeof(BuffManager), nameof(BuffManager.Remove)),
                postfix: new HarmonyMethod(typeof(HarmonyPatch), nameof(BuffManager_Remove_Postfix)));
        }


        public static bool BuffManager_Apply_Prefix(BuffManager __instance, Buff buff)
        {
            if (buff == null)
            {
                Monitor.Log("Ignored invalid null buff.", LogLevel.Debug);
                return true;
            }
            else if (string.IsNullOrWhiteSpace(buff.id))
            {
                Monitor.Log("Ignored invalid buff with no ID.", LogLevel.Warn);
                return true;
            }
            else if (buff.millisecondsDuration <= 0 && buff.millisecondsDuration != -2)
            {
                Monitor.Log($"Ignored invalid buff '{buff.id}' with {((buff.millisecondsDuration < 0) ? "negative" : "no")} duration.", LogLevel.Warn);
                return true;
            }
            else
            {
                if (!__instance.IsLocallyControlled())
                {
                    return true;
                }

                List<Buff> singleBuffs = BuffHelper.SplitBuffIntoSingleStatBuffs(buff);
                Guid guid = Guid.Empty;

                foreach (var singleBuff in singleBuffs)
                {
                    var nonzeroEffect = BuffHelper.GetNonZeroEffects(singleBuff.effects).FirstOrDefault();
                    if (BuffTracker.EffectsDictionary.TryGetValue((nonzeroEffect.Key, nonzeroEffect.Value), out var existingGuid))
                    {
                        // Extend duration
                        if (__instance.AppliedBuffs.TryGetValue(existingGuid.ToString(), out var existingBuffValue))
                        {
                            if(!existingBuffValue.displaySource.Contains(singleBuff.displaySource)) existingBuffValue.displaySource = existingBuffValue.displaySource + "\n" + singleBuff.displaySource;
                            if (existingBuffValue.millisecondsDuration >= 0) existingBuffValue.millisecondsDuration += singleBuff.millisecondsDuration;
                        }
                    }
                    else
                    {
                        // New effect
                        var newGuid = Guid.NewGuid();
                        var guidString = newGuid.ToString();
                        BuffTracker.EffectsDictionary[(nonzeroEffect.Key, nonzeroEffect.Value)] = newGuid;
                        __instance.AppliedBuffs.Add(guidString, singleBuff);
                        __instance.AppliedBuffIds.Add(guidString);
                        Game1.buffsDisplay.updatedIDs.Add(guidString);
                    }
                }

                string[] actionsOnApply = buff.actionsOnApply;
                if (actionsOnApply != null && actionsOnApply.Length != 0)
                {
                    string[] actionsOnApply2 = buff.actionsOnApply;
                    foreach (string text in actionsOnApply2)
                    {
                        if (TriggerActionManager.TryRunAction(text, out var error, out var exception))
                        {
                            Monitor.Log($"Applied action [{text}] from buff '{buff.id}'.", LogLevel.Debug);
                        }
                        else
                        {
                            Monitor.Log($"Error applying Applied action [{text}] from buff '{buff.id}': {error}. {exception}", LogLevel.Error);
                        }
                    }
                }

                __instance.Dirty = true;
                buff.OnAdded();
                return false;

            }
        }

        public static void BuffManager_Remove_Postfix(string id)
        {
            if (id == "Pathoschild.TractorMod") return;
            var guid = Guid.TryParse(id, out var parsedGuid) ? parsedGuid : Guid.Empty;

            var keyToRemove = BuffTracker.EffectsDictionary
                .Where(kvp => kvp.Value == parsedGuid)
                .Select(kvp => kvp.Key)
                .FirstOrDefault();
            BuffTracker.EffectsDictionary.Remove(keyToRemove);
        }
    }
}
