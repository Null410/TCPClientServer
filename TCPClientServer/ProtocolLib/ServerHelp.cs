using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtocolLib
{
    public class ServerHelp : CSHelp
    {
        IDatabase database;
        public ServerHelp(string host, int port, IDatabase database, int receiveTimeout = 15000) : base(host, port, receiveTimeout)
        {
        }
    }
}
