using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using ProtocolLib;
using System.IO;

namespace TCPServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                ServerHelp server = new ServerHelp(new Settings("127.0.0.1", 8888), new Database(), null, 360_000);
                server.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        static string GetDatabasePath(string dbName = "ServerDB.mdf")
        {
            string dirName = Path.GetDirectoryName(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
            return Path.Combine(Directory.GetParent(dirName).FullName, dbName);
        }
        //функция для обработки запроса?
    }
}
