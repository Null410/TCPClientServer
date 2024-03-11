using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtocolLib
{
    public interface IDatabase
    {
        void Connect();
        bool TryGetUser(string login, out User user);
        int WriteSessionKey(int userId, string device, string app, byte[] key);
        void Disconnect();
    }
}
