using ProtocolLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TCPClient
{
    internal class Program
    {
        static void WriteBytes(string str, byte[] e)
        {
            Console.WriteLine(str);
            for (int i = 0; i < e.Length; ++i)
            {
                Console.Write(e[i] + " ");
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            Console.ReadLine();
            Parallel.For(0, 10, TryLogin);
            Console.ReadKey();
        }
        static void TryLogin(int n)
        {
            ClientHelp client = new ClientHelp("127.0.0.1", 8888, "device", "app", 360_000);
            string value = "user";
            try
            {
                var date = DateTime.Now;
                Console.WriteLine(date + "=" + n);
                if (client.TryLogin(value, value, out byte[] SK, out int sessionId) == AuthCode.Success)
                {
                    Console.WriteLine((DateTime.Now - date) + "+" + n);
                    return;
                }
                Console.WriteLine("-" + n);
            }
            catch (Exception ex)
            {
                Console.WriteLine("-" + n);
                Console.WriteLine(ex.Message);
            }
        }
    }
}
