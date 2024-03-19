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
            Console.WriteLine("Значение: ");
            value = Console.ReadLine();
            ClientHelp client = new ClientHelp("127.0.0.1", 8888, "device:app", 15_000);
            if (client.TryLogin(value, value, out byte[] SK, out int sessionId) == AuthCode.Success)
            {
                Console.WriteLine($"+ session id: {sessionId}");
                WriteBytes("SK:", SK);
                byte[] bytes = getBytes();
                while (true)
                {
                    AuthCode code = client.Request(sessionId, SK, bytes, out byte[] responce);
                    if (code != AuthCode.Success)
                    {
                        Console.WriteLine(code);
                    };
                    WriteBytes("Ответ:", responce);
                }
            }
            Console.ReadKey(false);
        }
        static byte[] getBytes(int n = 1000)
        {
            byte[] res = new byte[n];
            for(int i = 0; i < n; ++i)
            {
                res[i] = (byte)i;
            }
            return res;
        }
        static void TryLogin(int n)
        {
            ClientHelp client = new ClientHelp("127.0.0.1", 8888, "device:app", 15000);
           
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
        static void test()
        {
            int count = 0;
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
    }
}
