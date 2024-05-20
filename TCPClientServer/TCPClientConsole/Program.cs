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
        static int minId = 0;
        static void Main(string[] args)
        {
            bool tmp = true;
            while (tmp)
            {
                Console.WriteLine("\nАутентификация \"user\"...");
                Console.WriteLine("Выбор опции:\n1 - одиночная аутентификация\n2 - тестовая многопользовательская аутентификация");
                Console.Write("Опция: ");
                var key = Console.ReadKey(false).KeyChar;
                Console.WriteLine("\n");
                switch (key)
                {
                    case '1':
                        minId = 0;
                        TryLogin(ReadInt("Номер: "));
                        break;
                    case '2':
                        minId = 50;
                        LoginCount(ReadInt("Число пользователей: "));
                        break;
                    default:
                        tmp = false;
                        break;
                }
            }
        }
        static int ReadInt(string str)
        {
            int count;
            do
            {
                Console.Write(str);
            } while (!int.TryParse(Console.ReadLine(), out count));
            return count;
        }
        static void LoginCount(int count)
        {
            Parallel.For(0, count, TryLogin);
        }
        static void TryLogin(int n)
        {
            ClientHelp client = new ClientHelp("127.0.0.1", 8888, "device:app", 15000);
            string tmp = $"{value}{minId + n}";
            try
            {
                var date = DateTime.Now;
                Console.WriteLine($"[{date}] : {tmp}");
                if (client.TryLogin(tmp, tmp, out byte[] SK, out int sessionId) == AuthCode.Success)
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
