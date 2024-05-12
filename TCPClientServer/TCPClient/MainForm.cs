using ProtocolLib;
using RequestLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ProtocolLib.ServerHelp;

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
            string fileName = null;
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                if (openFileDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                bytes = File.ReadAllBytes(openFileDialog.FileName);
                fileName = Path.GetFileName(openFileDialog.FileName);
            }
            bytes = RequestHelp.FileToRequestData(bytes, DataHelp.GetBytes(fileName));
            byte[] request = RequestHelp.AddCode(bytes, QueryCode.SendFile);
            if (isBadRequest(sessionHelp.Request(request, out byte[] responce)))
            {
                return;
            }
            if (!GetBoolResponce(responce))
            {
                MessageBox.Show("Файл не добавлен!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadFilesList();            
        }
        bool GetBoolResponce(byte[] responce)
        {
            return responce.Length == 0 ? false : BitConverter.ToBoolean(responce, 0);
        }

        private void управлениеСессиямиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var dialogResult = new SessionsForm(sessionHelp).ShowDialog();
            if (dialogResult == DialogResult.Abort)
            {
                DialogResult = DialogResult.Abort;
            }
        }

        private void выйтиИзСистемыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Текущая сессия будет завершена. Удалить данные о текущей сессии?",
               "Подвердите действие",
               MessageBoxButtons.YesNoCancel,
               MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;
            try
            {
                byte[] request = RequestHelp.AddCode(BitConverter.GetBytes(sessionHelp.sessionInfo.Id),
                   QueryCode.DeleteSession);
                var authCode = sessionHelp.Request(request, out byte[] responce);
                if (authCode != AuthCode.Success)
                {
                    throw new Exception();
                }
                EnterForm.DeleteSessionInfo();
            }
            catch (Exception)
            {
                MessageBox.Show("Данные не удалены!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult = DialogResult.Abort;
        }
        void LoadFilesList()
        {
            if (isBadRequest(sessionHelp.Request(QueryCode.FilesList, out byte[] responce)))
            {
                return;
            }

            DataTable dt = RequestHelp.DataTableFromXMLString(DataHelp.GetString(responce));
            listView1.Items.Clear();
            if (dt == null) return;
            foreach (DataRow row in dt.Rows)
            {
                ListViewItem item = new ListViewItem(row[0].ToString());
                for (int i = 1; i < dt.Columns.Count; i++)
                {
                    item.SubItems.Add(row[i].ToString());
                }
                listView1.Items.Add(item);
            }
        }
        bool isBadRequest(AuthCode code)
        {
            if (code != AuthCode.Success)
            {
                if (SessionHelp.IsUserFault(code))
                {
                    DialogResult = DialogResult.Abort;
                    return true;
                }
            }
            return false;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadFilesList();
            }
            catch (SocketException)
            {
                MessageBox.Show("Не удалось подключиться к серверу!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }
        }
    }
}
