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
        static string value;
        static int minId = 0;
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nВыбор опции:" +
                    "\n1 - одиночная аутентификация" +
                    "\n2 - тестовая многопользовательская аутентификация" +
                    "\nESC - Выход");
                Console.Write("Опция: ");
                var consoleKey = Console.ReadKey(false);
                if (consoleKey.Key == ConsoleKey.Escape)
                {
                    break;
                }
                var key = consoleKey.KeyChar;
                Console.WriteLine("\n");
                switch (key)
                {
                    case '1':
                        Console.Write("Логин:");
                        string login = Console.ReadLine();
                        Console.Write("Пароль:");
                        string password = ReadPassword();
                        TryLogin(login, password);
                        break;
                    case '2':
                        Console.Write("Шаблон логина:");
                        value = Console.ReadLine();
                        minId = ReadInt("Стартовый номер: ");
                        RepeatLoginCount(ReadInt("Число пользователей: "));
                        break;
                    default:
                        break;
                }
            }
        }
        static void RepeatLoginCount(int userCount)
        {
            char key = '1';
            do
            {
                LoginCount(userCount);
                Console.WriteLine($"\nНажмите '{key}', чтобы повторить аутентификации с заданными параметрами");
                key = Console.ReadKey(false).KeyChar;
                Console.WriteLine("\n");
            } while (key == '1');
            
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
        static string ReadPassword()
        {
            string password = "";
            while (true)
            {

                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                password += key.KeyChar;
            }
            return password;
        }
        static void LoginCount(int count)
        {
            Parallel.For(0, count, TryLogin);
        }
        static void TryLogin(int n)
        {
            string tmp = $"{value}{minId + n}";
            TryLogin(tmp, tmp);
        }
        static void TryLogin(string login, string password)
        {
            ClientHelp client = new ClientHelp("127.0.0.1", 8888, "device:app", 15000);
            try
            {
                var date = DateTime.Now;
                Console.WriteLine($"[{date}] : {login}");
                if (client.TryLogin(login, password, out byte[] SK, out int sessionId) == AuthCode.Success)
                {
                    Console.WriteLine("+ Успешно! " + login + " : " + (DateTime.Now - date));
                    return;
                }
                Console.WriteLine("-" + login);
            }
            catch (Exception ex)
            {
                Console.WriteLine("-" + login + " : " + ex.Message);
            }
        }
    }
}
