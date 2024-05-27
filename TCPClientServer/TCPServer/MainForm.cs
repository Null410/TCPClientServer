using ProtocolLib;
using RequestLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TCPServer
{
    public partial class MainForm : Form
    {
        delegate void writeLogDelegate(string value);

        writeLogDelegate wlDelegate;
        readonly int MaxLogSize = 10_000;
        readonly int receiveTimeout = 15_000;
        int logSleep;
        ServerHelp server;
        UsersForm usersForm;
        DBHelper dbHelper;
        static string filesDirPath = Application.StartupPath + "\\" + Properties.Resources.FilesDirName;
        static string settingsPath = Application.StartupPath + "\\" + Properties.Resources.SettingsFileName;

        public MainForm()
        {
            InitializeComponent();
            wlDelegate = new writeLogDelegate(WriteLogWithTime);
            logSleep = 300;
            usersForm = null;
            dbHelper = new DBHelper(GetDatabasePath());
            SetServerParams();
        }
        void SetServerParams(ProtocolLib.Settings settings)
        {
            server = new ServerHelp(settings, dbHelper, ProcessRequest, receiveTimeout, WriteLog);
            server.SetMaxReceiveSize(RequestHelp.MaxReceiveByteSize);
        }
        void SetServerParams()
        {
            if (File.Exists(settingsPath))
            {
                try
                {
                    SetServerParams(DataHelp.DeserializeFromFile<Settings>(settingsPath));
                    return;
                }
                catch (Exception) { }

            }
            SetServerParams(new ProtocolLib.Settings());
        }
        private byte[] ProcessRequest(int sessionId, byte[] data)
        {
            byte[] responce = null;
            try
            {
                int fileId;
                var code = RequestHelp.GetCodeFromRequestBytes(data, out byte[] request);
                switch (code)
                {
                    case QueryCode.SessionList:
                        responce = DataHelp.GetBytes(RequestHelp
                            .DataTableToXMLString(dbHelper
                            .GetAllSessions(sessionId)));
                        break;
                    case QueryCode.DeleteSession:
                        responce = BitConverter.GetBytes(dbHelper
                            .TryDeleteUserSession(sessionId, BitConverter.ToInt32(request, 0)));
                        break;
                    case QueryCode.FilesList:
                        responce = DataHelp.GetBytes(RequestHelp
                            .DataTableToXMLString(dbHelper
                            .GetUserFilesList(sessionId)));
                        break;
                    case QueryCode.SendFile:
                        responce = BitConverter.GetBytes(TryAddFile(sessionId, request));
                        break;
                    case QueryCode.GetFile:
                        fileId = BitConverter.ToInt32(request, 0);
                        responce = GetFileResponce(sessionId, fileId);
                        break;
                    case QueryCode.DeleteFile:
                        fileId = BitConverter.ToInt32(request, 0);
                        responce = BitConverter.GetBytes(dbHelper.TryDeleteFile(fileId, sessionId));
                        break;
                    case QueryCode.DeleteOtherSessions:
                        responce = BitConverter.GetBytes(dbHelper.DeleteOtherUserSession(sessionId));
                        break;
                }
            }
            catch (Exception ex)
            {
                WriteLog($"[{sessionId}]: {ex.Message}");
            }
            return responce;
        }
        byte[] GetFileResponce(int sessionId, int fileId)
        {
            var filePath = dbHelper.GetFilePath(fileId, sessionId);
            if (filePath == null || !File.Exists(filePath)) 
            {
                return null;
            }
            var fileName = dbHelper.GetFileName(fileId, sessionId);
            byte[] bytes = File.ReadAllBytes(filePath);
            return RequestHelp.FileToRequestData(bytes, DataHelp.GetBytes(fileName));
        }
        bool TryAddFile(int sessionId, byte[] requestBytes)
        {
            RequestHelp.FileFromRequestData(requestBytes, out byte[] fileName, out byte[] bytes);
            int userId = dbHelper.GetUserId(sessionId);
            if (userId <= 0) 
            { 
                return false;  
            }
            string dirPath = GetDirPath(userId);// Path.Combine(filesDirPath, userId.ToString());
            if(!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }
            return dbHelper.TryAddFile(sessionId, bytes, dirPath, DataHelp.GetString(fileName));
        }
        public static string GetDirPath(int userId)
        {
            return Path.Combine(filesDirPath, userId.ToString());
        }
        void MenuItemEnabled(bool enabled)
        {
            button1.Enabled = settings_tsmi.Enabled = enabled;
            button2.Enabled = !enabled;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MenuItemEnabled(false);
            StartServer();
        }
        async void StartServer()
        {
            await Task.Run(() =>
            {
                try
                {
                    server.Start();
                }
                catch (Exception ex)
                {
                    WriteLog(ex.Message);
                    server.Stop();
                }
            });
            MenuItemEnabled(true);
        }
        void WriteLog(string value)
        {
            value = DateTime.Now.ToString("[HH:mm:ss] ") + value + "\n";
            if (richTextBox1.InvokeRequired)
            {
                _ = Task.Run(() =>
                {
                    Thread.Sleep(logSleep);
                    this.Invoke(wlDelegate, value);
                });
                return;
            }
            WriteLogWithTime(value);
        }
        void WriteLogWithTime(string value)
        {
            if (richTextBox1.Text.Length + value.Length > MaxLogSize)
            {
                ClearFirstLog(value.Length);
                //richTextBox1.AppendText("\n");
            }
            richTextBox1.AppendText(value);
            richTextBox1.ScrollToCaret();
        }
        void ClearFirstLog(int count)
        {
            richTextBox1.Text = richTextBox1.Text.Remove(0, count);
        }
        string GetDatabasePath(string dbName = "ServerDB.mdf")
        {
            string dirName = Path.GetDirectoryName(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
            return Path.Combine(Directory.GetParent(dirName).FullName, dbName);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            server.Stop();
        }

        private void users_tsmi_Click(object sender, EventArgs e)
        {
           if (usersForm != null)
            {
                usersForm.Focus();
                return;
            }
            usersForm = new UsersForm(dbHelper, UserFormClose);
            usersForm.Show();
        }
        void UserFormClose()
        {
            usersForm = null;
            // если сервер не запущен
            if (button1.Enabled)
            {
                dbHelper.Disconnect();
            }
        }

        private void settings_tsmi_Click(object sender, EventArgs e)
        {
            var settingsForm = new 
                SettingsForm(server.ServerSettings);
            if (settingsForm.ShowDialog() != DialogResult.OK) return;
            SetServerParams(settingsForm.settings);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = string.Empty;
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ = new About().ShowDialog();
        }
    }
}
