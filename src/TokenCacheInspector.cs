using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testHarmony
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;

    public class TokenCacheInspector
    {
        public static void InspectCache(object tokenCacheHolder)
        {
            // 1. Get the internal dictionary field
            FieldInfo dictField = tokenCacheHolder.GetType()
                .GetField("tokenCacheDictionary", BindingFlags.NonPublic | BindingFlags.Instance);

            if (dictField == null)
            {
                Console.WriteLine("Dictionary field not found");
                return;
            }

            // 2. Get the dictionary value
            var dictionary = dictField.GetValue(tokenCacheHolder) as IDictionary<object, object>;
            if (dictionary == null)
            {
                Console.WriteLine("Dictionary is null or not IDictionary");
                return;
            }

            Console.WriteLine($"Dictionary contains {dictionary.Count} entries:");

            // 3. Inspect each entry
            foreach (var kvp in dictionary)
            {
                Console.WriteLine("\n--- Cache Entry ---");

                // Inspect the key (TokenCacheKey)
                Console.WriteLine("[Key]");
                InspectObject(kvp.Key);

                // Inspect the value (AuthenticationResultEx)
                Console.WriteLine("\n[Value]");
                InspectObject(kvp.Value);
            }
        }

        private static void InspectObject(object obj)
        {
            if (obj == null)
            {
                Console.WriteLine("(null)");
                return;
            }

            Type type = obj.GetType();
            Console.WriteLine($"Type: {type.FullName}");

            // Get all properties (public and non-public)
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

            foreach (PropertyInfo prop in properties)
            {
                try
                {
                    object value = prop.GetValue(obj);
                    Console.WriteLine($"{prop.Name}: {FormatValue(value)}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{prop.Name}: [Error: {ex.Message}]");
                }
            }
        }

        private static string FormatValue(object value)
        {
            if (value == null) return "(null)";
            if (value is string str) return str;
            if (value is DateTime dt) return dt.ToString("o");

            // Handle collections
            if (value is System.Collections.IEnumerable enumerable && !(value is string))
            {
                var items = new List<string>();
                foreach (var item in enumerable)
                {
                    items.Add(item?.ToString() ?? "(null)");
                }
                return $"[{string.Join(", ", items)}]";
            }

            return value.ToString();
        }
    }
}