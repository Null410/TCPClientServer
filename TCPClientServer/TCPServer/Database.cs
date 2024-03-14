using ProtocolLib;
using System;
using System.Data.SqlClient;

namespace TCPServer
{
    internal class Database : IDatabase
    {
        protected SqlConnection connection;
        string dbFileName;
        public Database(string fileName)
        {
            dbFileName = fileName;
        }
        public void Connect()
        {
            var connString = $@"Data Source=(LocalDB)\MSSQLLocalDB;
                AttachDbFilename={dbFileName};
                Integrated Security=True";
            connection = new SqlConnection(connString);
            try
            {
                connection.Open();
            }
            catch (Exception ex)
            {
                Disconnect();
                throw ex;
            }
        }
        public bool TryGetUser(string login, out User user)
        {
            user = new User(1, login, ServerHelp.GetHSP(login, login));
            return true;
        }
        public int WriteSessionKey(int userId, string device, string app, byte[] key)
        {
            return 1;
        }
        public bool TryAddUser(string login, byte[] HSP)
        {
            return false;
        } 
        public void Disconnect()
        {
            if (connection is null) return;
            if (connection.State != System.Data.ConnectionState.Closed)
                connection.Close();
            connection = null;
            //instance = null;
        }
    }
}