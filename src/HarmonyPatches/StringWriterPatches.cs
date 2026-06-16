using HarmonyLib;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using testHarmony.HarmonyPatches;

namespace testHarmony
{
    internal class StringWriterPatches
    {
        public static void ApplyPatch()
        {
            Harmony harmony = new Harmony(nameof(StringWriterPatches));
            
            Type type = typeof(StringWriterPatches);
            Type targetType = typeof(StringWriter);

            // override ToString
            harmony.Patch(targetType.GetMethod("ToString", new Type[] { }),
                //prefix: new HarmonyMethod(type, nameof(ToStringPostfix)));
                postfix: new HarmonyMethod(type, nameof(StringWriterPatches.ToStringPostfix)));
        }

        public static void ToStringPostfix(ref string __result)
        {
            __result = "returning the string that I want";
        }
    }
}
