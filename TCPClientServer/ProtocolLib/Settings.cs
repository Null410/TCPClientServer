using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ProtocolLib
{
    public class Settings
    {
        public string Host { get; protected set; }
        public int Port { get; protected set; }
        public Settings(string host, int port) 
        {
            Host = host;
            Port = port;
        }
        public Settings()
        {
            Host = "127.0.0.1";
            Port = 8888;
        }
    }
}
