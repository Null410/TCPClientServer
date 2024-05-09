using ProtocolLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TCPClient
{
    public class SessionInfo : User
    {
        public string Login {get; private set;}
        public SessionInfo(string login, int id, byte[] key) : base(id, key)
        {
            Login = login;
        }
        public void ChangeSessionKey(byte[] key)
        {
            Array.Copy(this.Key, key, this.Key.Length); 
        }
    }
}
