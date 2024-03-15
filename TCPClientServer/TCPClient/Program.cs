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
        static string value = "user";
        static void Main(string[] args)
        {
            int count = 0;
            Console.WriteLine("Значение: ");
            value = Console.ReadLine();
            do
            {
                Console.WriteLine("Число аутентификаций: ");
            } while (!int.TryParse(Console.ReadLine(), out count));
            
            do
            {
                /*for(int i = 0; i < count; ++i)
                {
                    TryLogin(i);
                    Thread.Sleep(1000);
                }*/
                Parallel.For(0, count, TryLogin);
            } while (Console.ReadKey(false).Key != ConsoleKey.Escape);
        }
        static void TryLogin(int n)
        {
            ClientHelp client = new ClientHelp("127.0.0.1", 8888, "device", "app", 15000);
           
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
