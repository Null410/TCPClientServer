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
            var code = RequestHelp.GetCodeFromRequestBytes(data, out byte[] request);
            switch (code)
            {
                case QueryCode.SessionList:
                    string toSend = RequestHelp.DataTableToXMLString(dbHelper.GetAllSessions(sessionId));
                    responce = DataHelp.GetBytes(toSend);
                    break;
                case QueryCode.DeleteSession:
                    responce = BitConverter.GetBytes(dbHelper.TryDeleteUserSession(sessionId));
                    break;
                case QueryCode.SendFile:
                    //File.WriteAllBytes("clientFile", request);
                    responce = request;
                    break;
            }
            /*string str = DataHelp.GetString(data);
            WriteLog(sessionId + " send " + str);
            return data;*/
            //File.WriteAllBytes("clientFile", data);
            return responce;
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
    }
}
