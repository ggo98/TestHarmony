using CnD.Core.Exceptions;
using CnD.Core.Threading.Tasks;
using Microsoft.Graph;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using testHarmony.HarmonyPatches;
using static HarmonyLib.Code;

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
            var token = "eyJ0eXAiOiJKV1QiLCJub25jZSI6Im1YODdBOVVDLTNfWGNvN1RtUFlreHhMd1B4YU0tTnFxZU43MS05LWRtek0iLCJhbGciOiJSUzI1NiIsIng1dCI6IkpZaEFjVFBNWl9MWDZEQmxPV1E3SG4wTmVYRSIsImtpZCI6IkpZaEFjVFBNWl9MWDZEQmxPV1E3SG4wTmVYRSJ9.eyJhdWQiOiIwMDAwMDAwMy0wMDAwLTAwMDAtYzAwMC0wMDAwMDAwMDAwMDAiLCJpc3MiOiJodHRwczovL3N0cy53aW5kb3dzLm5ldC9mODI4MTc3OS02YjU3LTQwNGEtOTgxMC02NWViNWEwMmI2NzEvIiwiaWF0IjoxNzU0MzIxMDQxLCJuYmYiOjE3NTQzMjEwNDEsImV4cCI6MTc1NDMyNTg0OCwiYWNjdCI6MCwiYWNyIjoiMSIsImFjcnMiOlsicDEiXSwiYWlvIjoiQVdRQW0vOFpBQUFBMDRFYXUrdnRudkZEY1ZkMGhEamIvYkI1alBoV0ZHc0x3TWpldDVsVG5UOC85bzR4ekEvWEVsRU9ETVM5d3pJaklZYjhDajhuNWg1bGF1WG90MUR2dGk4dVBIOC9xYndjb2RXRG1NOUsySEJvU0grNVBqRHVpZXNCV05weGJPL0UiLCJhbXIiOlsicHdkIiwibWZhIl0sImFwcF9kaXNwbGF5bmFtZSI6IkNuRCBTTVRQIEFwcCIsImFwcGlkIjoiMTAxZDU1OWUtM2E4YS00YWM2LWJkZTEtYTM5MTdjZGYyYzAxIiwiYXBwaWRhY3IiOiIwIiwiZmFtaWx5X25hbWUiOiJnZyIsImdpdmVuX25hbWUiOiJvbGl2aWVyIiwiaWR0eXAiOiJ1c2VyIiwiaXBhZGRyIjoiMmEwMTpjYjA0OjcyMTozOTAwOmM5Zjg6M2ZhNDo2OGVmOmZlZWEiLCJuYW1lIjoiZ2dvIiwib2lkIjoiMzU5ZmE3ZTYtMTNkMy00ZGMwLWI5MTAtNjhmOWI5MTRjZTBmIiwicGxhdGYiOiIzIiwicHVpZCI6IjEwMDMyMDA0Nzc3MEM0OTkiLCJyaCI6IjEuQVVzQWVSY28tRmRyU2tDWUVHWHJXZ0syY1FNQUFBQUFBQUFBd0FBQUFBQUFBQUJHQVdaTEFBLiIsInNjcCI6IkZpbGVzLlJlYWRXcml0ZSBNYWlsLlNlbmQgU01UUC5TZW5kIFVzZXIuUmVhZCBwcm9maWxlIG9wZW5pZCBlbWFpbCIsInNpZCI6IjAwM2UyMjU5LTc0ODctYzAxYy1lYTZlLWEwZDQ5ZGNkNmEwOCIsInNpZ25pbl9zdGF0ZSI6WyJrbXNpIl0sInN1YiI6IlpOOWJxOWZ4ZTFmZEVUcGZVZmdPbTVHd2RrNnhwMlNlRUVCc1RKM2ZxYXMiLCJ0ZW5hbnRfcmVnaW9uX3Njb3BlIjoiRVUiLCJ0aWQiOiJmODI4MTc3OS02YjU3LTQwNGEtOTgxMC02NWViNWEwMmI2NzEiLCJ1bmlxdWVfbmFtZSI6Imdnb0BjbGlja2FuZGRlY2lkZW9yaWdpbmUub25taWNyb3NvZnQuY29tIiwidXBuIjoiZ2dvQGNsaWNrYW5kZGVjaWRlb3JpZ2luZS5vbm1pY3Jvc29mdC5jb20iLCJ1dGkiOiI0MXdxM0ZYdFlVbXhaZHhhUWc5S0FBIiwidmVyIjoiMS4wIiwid2lkcyI6WyI2MmU5MDM5NC02OWY1LTQyMzctOTE5MC0wMTIxNzcxNDVlMTAiLCJiNzlmYmY0ZC0zZWY5LTQ2ODktODE0My03NmIxOTRlODU1MDkiXSwieG1zX2Z0ZCI6InJtM295dTVNaEdQemhDYUVjX2QtczdiUDRMQnhXREkxaHU3aDMwRzdZenNCWm5KaGJtTmxZeTFrYzIxeiIsInhtc19pZHJlbCI6IjMwIDEiLCJ4bXNfc3QiOnsic3ViIjoiNWV4TFd3QklhQndSRUlkR0JEWmlOTFRmbmhXaFpuZXpUcUJQUUVlYWhqUSJ9LCJ4bXNfdGNkdCI6MTczOTg2OTM0MiwieG1zX3RkYnIiOiJFVSJ9.hDozSLqZT260O1GqsbYb1iBymLEAmB7WfXRZNDcNe85ZyfrooOIvt0k6SPV-LfYz2w1TQ6_X2s0hg8b1SGTN0iIHdT0nttpWA8xWSzOsnBIlMHJ-94_NihVCmorlihfWBzUg45pnSQhOtfIDfCEkIKdKBZN17PM_KId-Jma8rMNmbQKAADQxUeBMV77lAaT78yVRM0D82-ckghyfiSw7KawxDlEUe0u2dAdbtWEYJUycgblwmndbVujfFu0r5id2QlMQwJ54ZnWRh-KS1xb_NiatImkvUZgJhKJ_ufP4crMi5Iso7R4nn155v7tSHNX2NWmocJgldN6DkY9agNYWSA";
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
