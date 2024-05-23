using ProtocolLib;
using RequestLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ProtocolLib.CSHelp;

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
        public AuthCode Request(byte[] request, out byte[] responce,
            SetProgress setProgress = null)
        {
            AuthCode authCode = clientHelp.Request(sessionInfo.Id, sessionInfo.Key,
                request, out responce, setProgress);
            if (authCode != AuthCode.ChangeSessionKey)
            {
                return authCode;
            }
            byte[] SK = new byte[sessionInfo.Key.Length];
            Array.Copy(sessionInfo.Key, SK, SK.Length);
            authCode = clientHelp.ChangeSessionKey(sessionInfo.Id, ref SK);
            if (authCode == AuthCode.Success)
            {
                sessionInfo.ChangeSessionKey(SK);
                if (!EnterForm.TrySaveSessionKey(sessionInfo))
                {
                    MessageBox.Show("Ошибка сохранения ключа!", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                authCode = Request(request, out responce);
            }
            return authCode;
        }
        public AuthCode Request(QueryCode code, out byte[] responce, SetProgress setProgress = null)
        {
            byte[] request = RequestHelp.GetBytesCode(code);
            return Request(request, out responce, setProgress);
        }
        static public bool IsUserFault(AuthCode code)
        {
            return code == AuthCode.UserNotFound || code == AuthCode.UserNotAuthenticated;
        }
    }
}
