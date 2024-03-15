using ProtocolLib;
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
    public partial class Form1 : Form
    {
        delegate void writeLogDelegate(string value);

        writeLogDelegate wlDelegate;
        readonly int MaxLogSize = 10000;
        int logSleep;
        ServerHelp server;
        public Form1()
        {
            InitializeComponent();
            wlDelegate = new writeLogDelegate(WriteLogWithTime);
            logSleep = 300;
            server = new ServerHelp("127.0.0.1", 8888, new Database(GetDatabasePath()), 15000, WriteLog);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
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
                    button1.Enabled = true;
                }
            });
            button1.Enabled = true;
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

        private void button2_Click(object sender, EventArgs e)
        {
            server.Stop();
        }

        private void button1_EnabledChanged(object sender, EventArgs e)
        {
            button2.Enabled = !button1.Enabled;
        }
        string GetDatabasePath(string dbName = "ServerDB.mdf")
        {
            string dirName = Path.GetDirectoryName(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
            return Path.Combine(Directory.GetParent(dirName).FullName, dbName);
        }
    }
}
