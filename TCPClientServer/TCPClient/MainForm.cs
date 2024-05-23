using ProtocolLib;
using RequestLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TCPClient.Properties;
using static ProtocolLib.CSHelp;

namespace TCPClient
{
    internal partial class MainForm : Form
    {
        SessionHelp sessionHelp;
        delegate void SetProgressDelegate(int per);
        SetProgressDelegate setProgressDelegate;
        public MainForm(SessionHelp sessionHelp)
        {
            InitializeComponent();
            setProgressDelegate = new SetProgressDelegate(setProgress);
            this.sessionHelp = sessionHelp;
            LoadImages();
        }

        async private void button1_Click(object sender, EventArgs e)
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
                if (bytes.Length > RequestHelp.MaxReceiveByteSize)
                {
                    MessageBox.Show($"Размер файла превышает {RequestHelp.MaxReceiveMByteSize} Мбайт!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                    return;
                }
                fileName = Path.GetFileName(openFileDialog.FileName);
            }
            if (isFileExists(fileName))
            {
                MessageBox.Show("Файл с таким именем уже добавлен!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            bytes = RequestHelp.FileToRequestData(bytes, DataHelp.GetBytes(fileName));
            ProgressbarShow(bytes.Length);
            bool res = await Task.Run(() =>  addFile(bytes));
            progressBar1.Value = progressBar1.Maximum;
            if (res)
            {
                MessageBox.Show($"Файл добавлен!",
                  "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            LoadFilesList();
            ProgressbarHide();
        }
        bool isFileExists(string fileName)
        {
            return listView1.FindItemWithText(fileName) != null;
        }
        void ProgressbarShow(int max, string title = "Загрузка файла...")
        {
            Text = title;
            progressBar1.Maximum = max;
            button1.Enabled = button3.Enabled = настройкиToolStripMenuItem.Enabled = false;
            progressBar1.Show();

        }
        void ProgressbarHide(string title = "TCPClient")
        {
            Text = title;
            //progressBar1.Hide();
            progressBar1.Value = 0;
            button1.Enabled = button3.Enabled = настройкиToolStripMenuItem.Enabled = true;
        }
        void setProgress(int per)
        {
            if (progressBar1.InvokeRequired)
            {
                _ = Task.Run(() =>
                {
                    this.Invoke(setProgressDelegate, per);
                });
                return;
            }
            progressBar1.Value = progressBar1.Maximum - per;
            //Text = per.ToString();
        }
        bool addFile(byte[] bytes)
        {
            byte[] request = RequestHelp.AddCode(bytes, QueryCode.SendFile);
            
            if (isBadRequest(sessionHelp.Request(request, out byte[] responce, setProgress)))
            {
                return false;
            }
            if (!GetBoolResponce(responce))
            {
                MessageBox.Show("Файл не добавлен!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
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
               MessageBoxIcon.Question);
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
            listView1.Columns.Clear();
            listView1.Items.Clear();
            if (dt == null) return;
            for (int i = 1; i < dt.Columns.Count; ++i)
            {
                listView1.Columns.Add(dt.Columns[i].ColumnName);
            }
            foreach (DataRow row in dt.Rows)
            {
                string fileName = row[1].ToString();
                ListViewItem item = new ListViewItem(fileName);
                item.Tag = row[0].ToString();
                for (int i = 2; i < dt.Columns.Count; i++)
                {
                    item.SubItems.Add(row[i].ToString());
                }
                item.ImageKey = GetImageKeyByExtension(Path.GetExtension(fileName)).ToString();
                listView1.Items.Add(item);
            }
            listView1.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            listView1.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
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
        void LoadImages()
        {
            listView1.SmallImageList = getImageList(16);
            listView1.LargeImageList = getImageList(48);
        }
        ImageList getImageList(int size)
        {
            ImageList imageList = new ImageList();
            imageList.ImageSize = new Size(size, size);
            imageList.ColorDepth = ColorDepth.Depth32Bit;
            imageList.Images.Add(ImageKey.file.ToString(), Resources.file);
            imageList.Images.Add(ImageKey.image.ToString(), Resources.image);
            imageList.Images.Add(ImageKey.media.ToString(), Resources.video);
            imageList.Images.Add(ImageKey.archive.ToString(), Resources.archive);
            imageList.Images.Add(ImageKey.pdf.ToString(), Resources.pdf);
            imageList.Images.Add(ImageKey.xls.ToString(), Resources.xls);
            return imageList;
        }
        ImageKey GetImageKeyByExtension(string extension)
        {
            extension = extension.ToLower();
            switch(extension)
            {
                case ".jpeg":
                case ".jpg":
                case ".png":
                    return ImageKey.image;
                case ".pdf":
                    return ImageKey.pdf;
                case ".mp3":
                case ".mp4":
                case ".avi":
                    return ImageKey.media;
                case ".rar":
                case ".zip":
                    return ImageKey.archive;
                case ".xls":
                case ".xlsx":
                    return ImageKey.xls;
                default:
                    return ImageKey.file;
            }
        }
        enum ImageKey
        {
            file,
            image,
            pdf,
            media,
            archive,
            xls
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            int fileId = GetSelectedFileId();

            var result = MessageBox.Show("Удалить выбранный файл?",
               "Подвердите действие",
               MessageBoxButtons.YesNoCancel,
               MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            byte[] request = RequestHelp.AddCode(BitConverter.GetBytes(fileId), QueryCode.DeleteFile);
            sessionHelp.Request(request, out byte[] responce);
            if (!BitConverter.ToBoolean(responce, 0))
            {
                MessageBox.Show("Файл не удалён!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MessageBox.Show("Файл удалён!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadFilesList();
        }

        private void listView1_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            ListView lv = (ListView)sender;
            if (lv.Tag == null || (int)lv.Tag > 0)
            {
                ListViewItem[] tmp = lv.Items.Cast<ListViewItem>().OrderBy(t => t.SubItems[e.Column].Text).ToArray();
                lv.Items.Clear();
                lv.Items.AddRange(tmp);
                lv.Tag = -1;
            }
            else
            {
                ListViewItem[] tmp = lv.Items.Cast<ListViewItem>().OrderByDescending(t => t.SubItems[e.Column].Text).ToArray();
                lv.Items.Clear();
                lv.Items.AddRange(tmp);
                lv.Tag = +1;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked) 
            { 
                listView1.View = View.LargeIcon; 
            }
            else
            {
                listView1.View = View.Details;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadFilesList();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            int fileId = GetSelectedFileId(out int size, out string fileName);
            string filePath = null;
            using (var sfd = new SaveFileDialog())
            {
                sfd.FileName = fileName;
                if (sfd.ShowDialog() != DialogResult.OK) return;
                filePath = sfd.FileName;
            }
            try
            {
                File.Create(filePath, size).Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось создать файл! [{ex.Message}]",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            LoadSaveFile(size, fileId, filePath);
        }
        async void LoadSaveFile(int size, int fileId, string path)
        {
            ProgressbarShow(size);
            bool res = await Task.Run(() => loadFile(fileId, path));
            
            progressBar1.Value = progressBar1.Maximum;
            if (res)
            {
                var dialogResult = MessageBox.Show($"Файл загружен! Открыть файл?\n{path}",
                      "Успешно", MessageBoxButtons.YesNo, MessageBoxIcon.Information,
                      MessageBoxDefaultButton.Button2);
                if (dialogResult != DialogResult.Yes) return;
                OpenFile(path);
            }
            ProgressbarHide();
        }
        void OpenFile(string path)
        {
            Process.Start(path);
        }
        bool loadFile(int fileId, string path)
        {
            // если ответ = 0, то файл файл не найден
            byte[] request = RequestHelp.AddCode(BitConverter.GetBytes(fileId), QueryCode.GetFile);
            sessionHelp.Request(request, out byte[] responce, setProgress);
            if (responce.Length == 0)
            {
                MessageBox.Show($"Файл не найден!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            try
            {
                RequestHelp.FileFromRequestData(responce, out byte[] fileName, out byte[] bytes);
                File.WriteAllBytes(path, bytes);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Файл не загружен!",
                   "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        int GetSelectedFileId()
        {
            return Convert.ToInt32(listView1.SelectedItems[0].Tag);
        }
        int GetSelectedFileId(out int fileSize, out string fileName)
        {
            var item = listView1.SelectedItems[0];
            fileSize = Convert.ToInt32(item.SubItems[1].Text);
            fileName = item.Text;
            return Convert.ToInt32(item.Tag);
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ = new About().ShowDialog();
        }
    }
}
