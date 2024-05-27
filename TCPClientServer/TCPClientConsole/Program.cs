using ProtocolLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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
        static int[][] timeArray;
        static int round;
        const string fileName = "TestData";
        const string fileExt = ".xlsm";
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            Console.Clear();
            while (true)
            {
                round = 0;
                Console.WriteLine("\nВыбор опции:" +
                    "\n1 - одиночная аутентификация" +
                    "\n2 - многопользовательская аутентификация" +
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
                        LoginCountMenu();
                        break;
                    default:
                        break;
                }
            }
        }
        static void LoginCountMenu()
        {
            int count = GetLoginData();
            Console.WriteLine("\nВыбор опции:" +
                    "\n1 - последовательная многопользовательская аутентификация" +
                    "\n2 - параллельная многопользовательская аутентификация" +
                    "\n3 - анализ изменения времени от числа одновременных аутентификаций");
            Console.Write("Опция: ");
            var key = Console.ReadKey(false).KeyChar;
            Console.WriteLine("\n");
            switch (key)
            {
                case '1':
                    LoginCountSerial(count);
                    break;
                case '2':
                    RepeatLoginCountParallel(count);
                    break;
                case '3':
                    LoginCountAnalysis(count);
                    break;
                default:
                    break;
            }
        }
        static int GetLoginData()
        {
            Console.Write("Шаблон логина:");
            value = Console.ReadLine();
            minId = ReadInt("Стартовый номер: ");
            return ReadInt("Число пользователей: ");
        }
        static void RepeatLoginCountParallel(int userCount)
        {
            char key = '1';
            do
            {
                LoginCountParallel(userCount);
                WriteFile("Parallel");
                Console.WriteLine($"\nНажмите '{key}', чтобы повторить аутентификации с заданными параметрами");
                key = Console.ReadKey(false).KeyChar;
                Console.WriteLine("\n");
            } while (key == '1');
            
        }
        static void WriteFile(string option)
        {
            string path = option + fileName + fileExt; 
            try
            {
                using (var sw = new StreamWriter(path))
                {
                    for (int i = 0; i < timeArray.Length; ++i)
                    {
                        for (int j = 0; j < timeArray[i].Length; ++j)
                        {
                            sw.Write(timeArray[i][j] + ";");
                        }
                        sw.WriteLine();
                    }
                    Console.WriteLine($"Данные записаны в файл \"{path}\"");
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Данные не записаны: {ex.Message}");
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
        static void LoginCountParallel(int count)
        {
            timeArray = getArray(count, 1);
            Parallel.For(0, count, TryLogin);
            round = 0;
        }
        static void LoginCountSerial(int count)
        {
            timeArray = getArray(count, 1);
            for (int i = 0; i < count; ++i)
            {
                TryLogin(i);
            }
            WriteFile("Serial");
        }
        static void LoginCountAnalysis(int count)
        {
            timeArray = getArray(count, count);
            for (; round < count; ++round)
            {
                Console.WriteLine("Пользователей: " + (round + 1));
                Parallel.For(0, round + 1, TryLogin);
            }
            WriteFile("Analysis");
        }
        static int[][] getArray(int n, int m)
        {
            int[][] res = new int[n][];
            for (int i = 0; i < n; ++i)
            {
                res[i] = new int[m];
            }
            return res;
        }
        static void TryLogin(int n)
        {
            string tmp = $"{value}{minId + n}";
            timeArray[n][round] = TryLogin(tmp, tmp);
        }
        static int TryLogin(string login, string password)
        {
            ClientHelp client = new ClientHelp("127.0.0.1", 8888, "device:app", 15000);
            try
            {
                var date = DateTime.Now;
                Console.WriteLine($"[{date}] : {login}");
                var stopwatch = Stopwatch.StartNew();
                AuthCode code = client.TryLogin(login, password, out byte[] SK, out int sessionId);
                stopwatch.Stop();
                double s = stopwatch.ElapsedMilliseconds / 1000f;// (DateTime.Now - date).Milliseconds / 1000f;
                Console.Write(code == AuthCode.Success ? "+ Успешно! " : "- ");
                Console.WriteLine(login + " : " + s + " с");                
                //Console.WriteLine("[" + stopwatch.ElapsedMilliseconds + " мс] ");
                return (int)stopwatch.ElapsedMilliseconds;
            }
            catch (Exception ex)
            {
                Console.WriteLine("-" + login + " : " + ex.Message);
                return -1;
            }
        }
    }
}
