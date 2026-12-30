using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace DotNetTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                ConnectionOptions conn = new ConnectionOptions();
                conn.Authentication = AuthenticationLevel.PacketIntegrity;
                Console.WriteLine("Auth Level {0}", conn.Authentication);

                string namesp = @"\\.\root\cimv2";
                var scope = new ManagementScope(namesp, conn);
                scope.Options.Authentication = AuthenticationLevel.PacketIntegrity;
                scope.Connect();
                if (scope.IsConnected)
                {
                    Console.WriteLine("==> CONNECTED");
                }
                else
                    Console.WriteLine("==> NOT CONNECTED");
            }
            catch
            {
                Console.WriteLine("==> FAILED");
            }
        }
    }
}
