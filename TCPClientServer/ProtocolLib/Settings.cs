//Settings.cs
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
