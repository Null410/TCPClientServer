using ProtocolLib;

namespace TCPServer
{
    internal class Database : IDatabase
    {
        public void Connect()
        {

        }
        public bool TryGetUser(string login, out User user)
        {
            user = new User(1, login, CryptHelp.GetHSP(login, login));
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