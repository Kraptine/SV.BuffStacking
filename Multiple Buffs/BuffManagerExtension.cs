using Force.DeepCloner;
using Netcode;
using StardewValley;
using StardewValley.Buffs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Multiple_Buffs
{
    internal static class BuffHelper
    {
        public static Dictionary<string, float> GetNonZeroEffects(BuffEffects effects)
        {
            var test = typeof(BuffEffects)
                .GetFields(BindingFlags.Public | BindingFlags.Instance)
                .Where(f => f.FieldType == typeof(NetFloat))
                .Select(f => new { Name = f.Name, Value = ((NetFloat)f.GetValue(effects)).Value })
                .Where(x => x.Value != 0f)
                .ToDictionary(x => x.Name, x => x.Value);

            return test;
        }

        public static List<Buff> SplitBuffIntoSingleStatBuffs(Buff originalBuff)
        {
            var result = new List<Buff>();
            var effects = GetNonZeroEffects(originalBuff.effects); // returns Dictionary<string, float>

            foreach (var kvp in effects)
            {
                var single = originalBuff.DeepClone();
                single.effects.Clear();
                var prop = typeof(BuffEffects).GetFields(BindingFlags.Public | BindingFlags.Instance)
                            .FirstOrDefault(f => f.Name.Equals(kvp.Key, StringComparison.OrdinalIgnoreCase));
                if (prop != null)
                {
                    var netFloat = prop.GetValue(single.effects) as NetFloat;
                    if (netFloat != null)
                    {
                        netFloat.Value = kvp.Value;
                    }
                }
                result.Add(single);
            }

            return result;
        }
    }
}
