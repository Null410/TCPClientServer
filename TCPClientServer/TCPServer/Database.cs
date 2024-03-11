using ProtocolLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TCPServer
{
    internal class Database : IDatabase
    {
        public void Connect()
        {

        }
        public bool TryGetUser(string login, out User user)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                user = new User(1, login, sha256.ComputeHash(Encoding.GetEncoding("windows-1251").GetBytes(login + login)));
            }
            return true;
        }
        public int WriteSessionKey(int userId, string device, string app, byte[] key)
        {
            return 1;
        }
        public void Disconnect()
        {

        }
    }
}
