using System;
using System.Diagnostics;

namespace testHarmony.HarmonyPatches
{
    internal class Utilities
    {
        internal static void PrintCallStack()
        {
            Console.WriteLine(new string('-', 77));
            //Console.WriteLine(Environment.StackTrace);
            var st = new StackTrace(1, true);
            var frames = st.GetFrames();
            foreach (var frame in frames)
            {
                string methodName = frame.GetMethod().Name;
                string className = frame.GetMethod().DeclaringType?.FullName;
                string fileName = frame.GetFileName();
                int lineNumber = frame.GetFileLineNumber();
                Console.WriteLine($"Method: {methodName}, Class: {className}, File: {fileName}, Line: {lineNumber}");
            }
        }
    }
}
