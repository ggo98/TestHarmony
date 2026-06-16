using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;

namespace testHarmony.HarmonyPatches
{
    internal class HtmlTextWriterPatches
    {
        public static void ApplyPatch()
        {
            Harmony harmony = new Harmony(nameof(HtmlTextWriterPatches));

            Type type = typeof(HtmlTextWriterPatches);
            Type targetType = typeof(HtmlTextWriter);

            harmony.Patch(targetType.GetMethod("Write", new Type[] { typeof(string) }),
                prefix: new HarmonyMethod(type, nameof(WritePrefix2)));
        }

        public static void WritePrefix1(char[] buffer, int index, int count)
        {
            Utilities.PrintCallStack();
        }

        public static void WritePrefix2(string s)
        {
            if (s.Contains("GGO test"))
            {
                var a = 123;
                Utilities.PrintCallStack();
            }
        }

        public static void WritePrefix3(char[] buffer)
        {
            Utilities.PrintCallStack();
        }

        public static void WriteLinePrefix1()
        {
            Utilities.PrintCallStack();
        }

        public static void WriteLinePrefix2(string value)
        {
            Utilities.PrintCallStack();
        }

        public static void WriteLinePrefix3(object Value)
        {
            Utilities.PrintCallStack();
        }
    }
}
