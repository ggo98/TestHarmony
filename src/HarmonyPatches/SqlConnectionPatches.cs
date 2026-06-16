using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Collections.Concurrent;
using System.Threading;
using CnD.Core.Collections.Concurrent;

namespace testHarmony
{
    internal class SqlConnectionPatches
    {
        public static void ApplyPatch()
        {
            //return;
            Harmony harmony = new Harmony(nameof(SqlConnectionPatches));

            Type type = typeof(SqlConnectionPatches);
            Type targetType = typeof(SqlConnection);
            harmony.Patch(targetType.GetMethod("Open", new Type[] { }),
                prefix: new HarmonyMethod(type, nameof(OpenPrefix)));

            var originalCtor = targetType.GetConstructor(new Type[] { });
            harmony.Patch(originalCtor,
                prefix: new HarmonyMethod(type, nameof(ctorPrefix)));

            var originalCtor1 = targetType.GetConstructor(new Type[] { typeof(string) });
            harmony.Patch(originalCtor1,
                prefix: new HarmonyMethod(type, nameof(SqlConnection_ctor1Prefix)),
                postfix: new HarmonyMethod(type, nameof(SqlConnection_ctor1Postfix)));

            var originalCtor2 = targetType.GetConstructor(new Type[] { typeof(string), typeof(SqlCredential) });
            harmony.Patch(originalCtor2,
                    prefix: new HarmonyMethod(type, nameof(SqlConnection_ctor2)));
        }

        static int _counter;

        static ConcurrentSet<string> _knownCnxStringsAndInitialCatalog = new ConcurrentSet<string>();
        static ConcurrentBag<string> _knownCnxStringsAndInitialCatalogLst = new ConcurrentBag<string>();

        private static string BuildKey(string connectionString)
        {
            SqlConnectionStringBuilder scsb = new SqlConnectionStringBuilder(connectionString);
            string dataSource = scsb.DataSource;
            string initialCatalog = scsb.InitialCatalog;
            string appName = scsb.ApplicationName;
            bool sspi = scsb.IntegratedSecurity;
            string ret = $"{dataSource}_{initialCatalog}_sspi={sspi}/{appName}";
            return ret;
        }

        public static void OpenPrefix(object __instance)
        {

            SqlConnection sqlConnection = (SqlConnection)__instance;
            if (null != sqlConnection.ConnectionString)
            {
                string connectionString = sqlConnection.ConnectionString;
                string key = BuildKey(connectionString);
                if (!_knownCnxStringsAndInitialCatalog.Contains(key))
                {
                    Console.WriteLine($"(open) {connectionString}");
                    //$"(ctor1) {connectionString}".OutputDebugString();
                    _knownCnxStringsAndInitialCatalog.Add(key);
                    _knownCnxStringsAndInitialCatalogLst.Add($"{(Interlocked.Increment(ref _counter).ToString("{D4}"))}_{key}");
                }
            }
            //Utilities.PrintCallStack();
        }

        public static void ctorPrefix(object __instance)
        {

            SqlConnection sqlConnection = (SqlConnection)__instance;
            //Utilities.PrintCallStack();
        }

        public static void SqlConnection_ctor1Prefix(object __instance, string connectionString)
        {
            //Console.WriteLine($"(ctor1Prefix) {connectionString}");
            string key = BuildKey(connectionString);
            if (!_knownCnxStringsAndInitialCatalog.Contains(key))
            {
                Console.WriteLine($"(ctor1Prefix) {connectionString}");
                //$"(ctor1Prefix) {connectionString}".OutputDebugString();
                _knownCnxStringsAndInitialCatalog.Add(key);
                _knownCnxStringsAndInitialCatalogLst.Add($"{(Interlocked.Increment(ref _counter).ToString("{D4}"))}_{key}");
            }
            //Utilities.PrintCallStack();
        }

        public static void SqlConnection_ctor1Postfix(object __instance, string connectionString)
        {
            string key = BuildKey(connectionString);
            if (!_knownCnxStringsAndInitialCatalog.Contains(key))
            {
                //$"(ctor1Postfix) {connectionString}".OutputDebugString();
                _knownCnxStringsAndInitialCatalog.Add(key);
                _knownCnxStringsAndInitialCatalogLst.Add($"{(Interlocked.Increment(ref _counter).ToString("{D4}"))}_{key}");
            }
            //Utilities.PrintCallStack();
        }

        public static void SqlConnection_ctor2(object __instance, string connectionString, SqlCredential credential)
        {
        }
    }
}