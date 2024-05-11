using ProtocolLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TCPServer
{
    public class DBHelper : Database
    {
        public DBHelper(string fileName): base(fileName){ }
        public DataTable GetUsers()
        {
            DataSet ds = new DataSet();
            var sql = "SELECT id \"№\", login \"Логин\" FROM users ORDER BY login";
            using (var da = new SqlDataAdapter(sql, connection))
            {
                da.Fill(ds);
            }
            return ds.Tables[0];
        }
        public bool IsConnected()
        {
            return connection != null && connection.State == ConnectionState.Open;
        }
        private DataTable getTable(SqlCommand cmd)
        {
            DataSet ds = new DataSet();
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(ds);
            }
            return ds.Tables[0];
        }
        public DataTable GetAllSessions(int sessionId)
        {
            var sql = "SELECT id, add_date \"Дата (UTC)\", device \"Устройство\", app \"Приложение\"" +
                " FROM sessions" +
                " WHERE user_id = (SELECT user_id FROM sessions WHERE id = @session_id)" +
                " ORDER BY add_date";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@session_id", sessionId);
            return getTable(cmd);
        }
        public DataTable GetUserSessions(int userId)
        {
            var sql = "SELECT id \"№\", add_date \"Дата (UTC)\", device \"Устройство\", app \"Приложение\"" +
                " FROM sessions" +
                " WHERE user_id = @user_id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@user_id", userId);
            return getTable(cmd);
        }
        public DataTable GetUserFilesList(int sessionId)
        {
            var sql = "SELECT id, name \"Имя файла\", size \"Размер, байт\"" +
                " FROM files" +
                " WHERE user_id = dbo.get_user_id(@sessionId)";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@user_id", sessionId);
            return getTable(cmd);
        }
        public string GetFilePath(int fileId, int sessionId)
        {
            var sql = "SELECT path FROM files WHERE id = @fileId" +
                " AND user_id = dbo.get_user_id(@sessionId)";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@fileId", fileId);
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            return cmd.ExecuteScalar()?.ToString();
        }
        public bool TryDeleteFile(int fileId, int sessionId)
        {
            string filepath = GetFilePath(fileId, sessionId);
            if (filepath == null) return false;
            SqlTransaction sqlTransaction = null;
            try
            {
                sqlTransaction = connection.BeginTransaction();
                deleteFile(fileId, sqlTransaction);
                // remove file
                ///!!!
                ///
            }
            catch (Exception)
            {
                sqlTransaction?.Rollback();
                return false;
            }
            sqlTransaction.Commit();
            return true;
        }
        private int deleteFile(int fileId, SqlTransaction sqlTransaction)
        {
            var sql = "DELETE FROM files WHERE id = @fileId";
            var cmd = new SqlCommand(sql, connection, sqlTransaction);
            return cmd.ExecuteNonQuery();
        }
        public bool TryAddFile(int sessionId, byte[] bytes)
        {
            // start transaction
            // insert file into files (get id) 
            // save file with id
            // transaction commit
            return false;
        }
        public bool TryDeleteUser(int userId)
        {
            var sql = "DELETE FROM users WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", userId);
            return cmd.ExecuteNonQuery() > 0;
        }
        public bool TryDeleteUserSession(int sessionId)
        {
            var sql = "DELETE FROM sessions WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", sessionId);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
