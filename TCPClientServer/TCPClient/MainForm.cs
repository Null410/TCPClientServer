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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TCPClient
{
    internal partial class MainForm : Form
    {
        SessionHelp sessionHelp;
        public MainForm(SessionHelp sessionHelp)
        {
            InitializeComponent();
            this.sessionHelp = sessionHelp;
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
            byte[] request = RequestHelp.AddCode(bytes, QueryCode.SendFile);
            var authCode = sessionHelp.Request(request, out byte[] responce);
            var queryCode = RequestHelp.GetCodeFromRequestBytes(responce, out byte[] value);
            
            File.WriteAllBytes("serverResponce", value);
            MessageBox.Show("Всё");
        }
        public void CloseForm()
        {
            DialogResult = DialogResult.Abort;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            var dialogResult = new SessionsForm(sessionHelp).ShowDialog();
            if (dialogResult == DialogResult.Abort)
            {
                DialogResult = DialogResult.Abort;
            }
        }
    }
}
