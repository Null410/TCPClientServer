using ProtocolLib;
using System;
using System.Collections.Generic;
using System.Linq;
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
            user = null; // new User(1, login, ServerHelp.GetHSP(login, login));
            return false;
        }
        public int WriteSessionKey(int userId, string device, string app, byte[] key)
        {
            return 1;
        }
        /*public bool TryAddUser(string login, byte[] HSP)
        {
            return false;
        }*/
        public void Disconnect()
        {

        }
    }
}
