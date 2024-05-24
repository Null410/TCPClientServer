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
        public int GetUserId(int sessionId)
        {
            var sql = "SELECT user_id FROM sessions WHERE id = @sessionId";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            var result = cmd.ExecuteScalar();
            return result == null ? -1 : Convert.ToInt32(result);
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
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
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
        public string GetFileName(int fileId, int sessionId)
        {
            var sql = "SELECT name FROM files WHERE id = @fileId" +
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
            //SqlTransaction sqlTransaction = null;
            try
            {
                //sqlTransaction = connection.BeginTransaction();
                deleteFile(fileId);//, sqlTransaction);
                RemoveFile(filepath);
            }
            catch (Exception)
            {
               // sqlTransaction?.Rollback();
                return false;
            }
            //sqlTransaction.Commit();
            return true;
        }
        private void RemoveFile(string path)
        {
            System.IO.File.Delete(path);
        }
        private int deleteFile(int fileId)//, SqlTransaction sqlTransaction)
        {
            var sql = "DELETE FROM files WHERE id = @fileId";
            var cmd = new SqlCommand(sql, connection);//, sqlTransaction);
            cmd.Parameters.AddWithValue("@fileId", fileId);
            return cmd.ExecuteNonQuery();
        }
        public bool TryAddFile(int sessionId, byte[] bytes, string dirPath, string fileName)
        {
            //SqlTransaction sqlTransaction = null;
            try
            {
                //sqlTransaction = connection.BeginTransaction();
                var fullPath = Path.Combine(dirPath, fileName);
                if (insertFile(fileName, fullPath, sessionId, bytes.Length) != 1)//, sqlTransaction) != 1)
                {
                    //sqlTransaction.Rollback();
                    return false;
                }
                addFile(bytes, fullPath);
            }
            catch (Exception)
            {
                //sqlTransaction?.Rollback();
                return false;
            }
            //sqlTransaction.Commit();
            return true;
        }
        void addFile(byte[] bytes, string fullPath)
        {
            File.WriteAllBytes(fullPath, bytes);
        }
        private int insertFile(string fileName, string fullPath, int sessionId, int size)//, SqlTransaction sqlTransaction)
        {
            var sql = "INSERT INTO files(name, user_id, size, path)" +
                " VALUES(@name, (SELECT user_id FROM sessions WHERE id = @sessionId), @size, @path)";
            var cmd = new SqlCommand(sql, connection);//, sqlTransaction);

            cmd.Parameters.AddWithValue("@name", fileName);
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            cmd.Parameters.AddWithValue("@size", size);
            cmd.Parameters.AddWithValue("@path", fullPath);

            return Convert.ToInt32(cmd.ExecuteNonQuery());
        }
        public bool TryDeleteUser(int userId)
        {
            var sql = "DELETE FROM users WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", userId);
            if (cmd.ExecuteNonQuery() > 0)
            {
                DeleteUserDir(userId);
                return true;
            };
            return false;
        }
        void DeleteUserDir(int userId)
        {
            string path = MainForm.GetDirPath(userId);
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
        }
        public bool TryDeleteUserSession(int sessionId)
        {
            var sql = "DELETE FROM sessions WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", sessionId);
            return cmd.ExecuteNonQuery() > 0;
        }
        public bool TryDeleteUserSession(int sessionId, int deleteId)
        {
            var sql = "DELETE FROM sessions WHERE id = @deleteId" +
                " AND user_id = dbo.get_user_id(@sessionId)";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@deleteId", deleteId);
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            return cmd.ExecuteNonQuery() > 0;
        }
        public int DeleteOtherUserSession(int sessionId)
        {
            var sql = "DELETE FROM sessions WHERE user_id = dbo.get_user_id(@sessionId)" +
                " AND id != @sessionId";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            return cmd.ExecuteNonQuery();
        }
    }
}
