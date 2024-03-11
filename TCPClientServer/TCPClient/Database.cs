using ProtocolLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TCPClient
{
    internal class Database : IDatabase
    {
        public void Connect()
        {

        }
        public bool TryGetUser(string login, out User user)
        {
            user = null;
            return false;
        }
        public bool TryWriteSessionKey(int userId, string device, string app, byte[] key)
        {
            return false;
        }
        public void Disconnect()
        {

        }
    }
}
