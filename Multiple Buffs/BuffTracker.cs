using StardewModdingAPI;
using StardewValley;
using StardewValley.Buffs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiple_Buffs
{
    internal class BuffTracker
    {
        public static Dictionary<(string Key, float Value), Guid> EffectsDictionary = new();

        public static List<string> GetKeys()
        {
            return EffectsDictionary.Keys.Select(k => k.Key).Distinct().ToList();
        }

        public static Dictionary<string, List<float>> GetGroupedValues()
        {
            return EffectsDictionary
                .Keys
                .GroupBy(k => k.Key)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(k => k.Value)
                          .ToList()
                );
        }

    }
}
