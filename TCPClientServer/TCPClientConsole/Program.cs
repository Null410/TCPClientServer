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
        static string value = "user";
         const int minId = 50;
        static void Main(string[] args)
        {
            int count = 0;
            do
            {
                Console.WriteLine("Число пользователей: ");
            } while (!int.TryParse(Console.ReadLine(), out count));

            do
            {
                Parallel.For(0, count, TryLogin);
            } while (Console.ReadKey(false).Key != ConsoleKey.Escape);
        }
        static void TryLogin(int n)
        {
            ClientHelp client = new ClientHelp("127.0.0.1", 8888, "device:app", 15000);
            string tmp = $"{value}{minId + n}";
            try
            {
                var date = DateTime.Now;
                Console.WriteLine($"[{date}] : {tmp}");
                if (client.TryLogin(value, value, out byte[] SK, out int sessionId) == AuthCode.Success)
                {
                    Console.WriteLine("+ " + tmp + " : " + (DateTime.Now - date));
                    return;
                }
                Console.WriteLine("-" + tmp);
            }
            catch (Exception ex)
            {
                Console.WriteLine("-" + tmp);
                Console.WriteLine(ex.Message);
            }
        }
    }
}
