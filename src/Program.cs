using CnD.Core.Exceptions;
using CnD.Core.Threading.Tasks;
using Microsoft.Graph;
using Microsoft.Identity.Client;
using System;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Web.UI;
using testHarmony.HarmonyPatches;

namespace testHarmony
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                new Program().Run();
            }
            catch (Exception ex)
            {
                string msg = ex.GetMessage();
                Console.WriteLine(msg);
            }
        }

        void Run()
        {
            const int SecurityProtocolTypeTls11 = 768;
            const int SecurityProtocolTypeTls12 = 3072;
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)(SecurityProtocolTypeTls12 | SecurityProtocolTypeTls11);

            HtmlTextWriterPatches.ApplyPatch();
            StringWriterPatches.ApplyPatch();
            SqlConnectionPatches.ApplyPatch();

            testSqlConnection();
            return;
            test();
            return;
            testReflection();
            return;
        }

        
        void testSqlConnection()
        {
            SqlConnection conn = new SqlConnection("server=.;Integrated security=yes");
            int a = 123;
        }

        void testHarmony()
        {
            TokenCache t = new TokenCache();

            using (StringWriter writer = new StringWriter())
            using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(writer))
            {
                htmlTextWriter.Write("hello");
                htmlTextWriter.Write("GGO test");
                Console.WriteLine(writer.ToString());
            }
        }

        void test()
        {
            var token = "ey...";
            //DelegateAuthenticationProvider b = new AuthenticationHeaderValue("Bearer", token);
            var credential = new DelegateAuthenticationProvider(async (request) => 
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            });

            var clt = new GraphServiceClient(credential);
            dynamic lst = clt.Me.Drive.Items["root"].Children.Request().GetAsync().WaitWithEvents();
            int a = 123;
        }

        void testReflection()
        {
            string assemblyName = @"C:\Users\ggo2\source\repos\testHarmony\bin\Debug\Microsoft.Identity.Client.dll";
            Assembly assembly = Assembly.LoadFile(assemblyName);
            Type[] types = assembly.GetTypes();

            Type authenticationResultExType = types.FirstOrDefault(t => t.Namespace == "Microsoft.Identity.Client.Internal"
             && t.Name == "AuthenticationResultEx");
            Type authenticationResultType = types.FirstOrDefault(t => t.Namespace == "Microsoft.Identity.Client"
                && t.Name == "AuthenticationResult");
            var authenticationResultEx = Activator.CreateInstance(authenticationResultExType);
            //var authenticationResult = Activator.CreateInstance(authenticationResultType, 
            //    new object[] 
            //    {
            //        "bearer",
            //        "eyxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            //        new DateTimeOffset("")
            //    }
            //    );

            int a = 123;
        }
    }
}
