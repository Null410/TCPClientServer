//SessionInfo.cs
using ProtocolLib;
using System;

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
            Array.Copy(key, Key, Key.Length); 
        }
    }
}
