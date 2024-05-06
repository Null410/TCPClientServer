using ProtocolLib;
using RequestLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TCPClient
{
    internal class SessionHelp
    {
        ClientHelp clientHelp;
        public SessionInfo sessionInfo { get; private set; }
        public string Device { get { return clientHelp.Device; } }
        public Settings ServerSettings { get { return clientHelp.ServerSettings; } }
        public SessionHelp(ClientHelp clientHelp, SessionInfo sessionInfo)
        {
            this.clientHelp = clientHelp;
            this.sessionInfo = sessionInfo;
        }
        public AuthCode Request(byte[] request, out byte[] responce)
        {
            return clientHelp.Request(sessionInfo.Id, sessionInfo.Key, request, out responce);
        }
        public AuthCode Request(QueryCode code, out byte[] responce)
        {
            byte[] request = RequestHelp.GetBytesCode(code);
            return clientHelp.Request(sessionInfo.Id, sessionInfo.Key, request, out responce);
        }
        static public bool IsUserFault(AuthCode code)
        {
            return code == AuthCode.UserNotFound || code == AuthCode.UserNotAuthenticated;
        }
    }
}
