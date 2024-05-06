using ProtocolLib;
using System;
using System.Data.SqlClient;
using System.Windows.Forms.VisualStyles;

namespace TCPServer
{
    public class Database : IDatabase
    {
        protected readonly string dateFormat = "yyyy-MM-dd HH:mm:ss";
        protected readonly char split = ':';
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
                Integrated Security=True;MultipleActiveResultSets=True";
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
            var sql = "SELECT id, HSP FROM users WHERE login=@login";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@login", login);
            user = null;
            try
            {
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        byte[] HSP = reader.GetSqlBinary(1).Value;
                        user = new User(id, HSP);
                    }
                    reader.Close();
                }
            }
            catch(InvalidOperationException)
            {
                return false;
            }
            return user != null;
            
        }
        public int WriteSessionKey(int userId, DateTime dateUtc, string deviceApp, byte[] key)
        {
            SqlTransaction sqlTransaction = null;
            try
            {
                string[] tmp = deviceApp.Split(split);
                sqlTransaction = connection.BeginTransaction();
                deleteSession(userId, tmp, sqlTransaction);
                int sessionId = writeSession(userId, dateUtc, tmp, key, sqlTransaction);
                sqlTransaction.Commit();
                return sessionId;
            }
            catch (Exception ex)
            {
                sqlTransaction?.Rollback();
                throw ex;
            }           
        }
        void deleteSession(int userId, string[] deviceApp, SqlTransaction transaction)
        {
            var sql = "DELETE FROM sessions" +
                " WHERE user_id = @userId" +
                " AND device = @device" +
                " AND app = @app;";
            var cmd = new SqlCommand(sql, connection, transaction);
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@device", deviceApp[0]);
            cmd.Parameters.AddWithValue("@app", deviceApp[1]);
            cmd.ExecuteNonQuery();
        }
        int writeSession(int userId, DateTime dateUtc, string[] deviceApp, byte[] key, SqlTransaction transaction)
        {
            var sql = "INSERT INTO sessions(user_id, add_date, session_key, device, app)" +
                " OUTPUT Inserted.id" +
                " VALUES(@userId, @date, @key, @device, @app)";
            var cmd = new SqlCommand(sql, connection, transaction);

            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@date", DateHelp.GetStrFromDate(dateUtc, dateFormat));
            cmd.Parameters.AddWithValue("@key", key);
            cmd.Parameters.AddWithValue("@device", deviceApp[0]);
            cmd.Parameters.AddWithValue("@app", deviceApp[1]);
            return (int)cmd.ExecuteScalar();
        } 
        public bool TryAddUser(string login, byte[] HSP)
        {
            var sql = "SELECT COUNT(1) FROM users WHERE login=@login";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@login", login);
            if ((int)cmd.ExecuteScalar() != 0)
            {
                return false;
            }
            return AddUser(login, HSP);
        }
        bool AddUser(string login, byte[] HSP)
        {
            var sql = "INSERT INTO users (login, HSP) VALUES (@login, @HSP)";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@HSP", HSP);
            return cmd.ExecuteNonQuery() > 0;
        }
        public bool TryGetSessionKey(int sessionId, out int userId, out Session session)
        {
            var sql = "SELECT user_id, add_date, session_key" +
                " FROM sessions" +
                " WHERE id=@sessionId";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            userId = -1;
            session = null;
            try
            {
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read()) 
                    { 
                        if (DateHelp.TryGetDateFromStr(reader.GetString(1), dateFormat, out DateTime date))
                        {
                            userId = reader.GetInt32(0);
                            byte[] SK = reader.GetSqlBinary(2).Value;
                            session = new Session(sessionId, SK, date);
                        }
                    }
                    reader.Close();
                }
            }
            catch (InvalidOperationException)
            {
                return false;
            }
            return session != null;
        }
        public void Disconnect()
        {
            if (connection is null) return;
            if (connection.State != System.Data.ConnectionState.Closed)
                connection.Close();
            connection = null;
        }
    }
}