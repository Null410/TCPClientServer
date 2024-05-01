using ProtocolLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TCPClient
{
    public partial class MainForm : Form
    {
        ClientHelp client;
        SessionInfo sessionInfo;
        //public delegate EnterVisible enterVisible();
        public MainForm(ClientHelp client, SessionInfo sessionInfo)
        {
            InitializeComponent();
            this.client = client;
            this.sessionInfo = sessionInfo;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte[] bytes = null;
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                if (openFileDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                bytes = File.ReadAllBytes(openFileDialog.FileName);
            }
            client.Request(sessionInfo.Id, sessionInfo.Key, bytes, out byte[] responce);
            File.WriteAllBytes("serverResponce", responce);
            MessageBox.Show("Всё");
        }
    }
}
