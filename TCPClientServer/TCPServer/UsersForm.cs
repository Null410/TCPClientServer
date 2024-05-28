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
using System.Xml;

namespace TCPServer
{
    public partial class UsersForm : Form
    {
        public delegate void onClosedDelegate();
        onClosedDelegate onClosed;
        DBHelper dbHelper;
        int selectedUserId;
        public UsersForm(DBHelper db, onClosedDelegate onClosed)
        {
            InitializeComponent();
            this.onClosed = onClosed;
            dbHelper = db;
            if (!dbHelper.IsConnected())
            {
                dbHelper.Connect();
            }
            FillUsers();
            ClearSelected();
        }
        void FillUsers()
        {
            Text = "Пользователи";
            try
            {
                DataTable ds = dbHelper.GetUsers();
                users_dgv.Columns.Clear();
                users_dgv.DataSource = ds;
                users_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
                users_dgv.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                Text += $" (всего: {users_dgv.RowCount})";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            add_password_tb.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void UsersForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            onClosed();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int userId = (int)users_dgv.Rows[e.RowIndex].Cells[0].Value;
            string login = users_dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
            SelectUser(userId, login);
        }
        void SelectUser(int userId, string login)
        {
            selectedUserId = userId;
            login_tb.Text = login;
            id_tb.Text = userId.ToString();
            LoadSessions(userId);
            tableLayoutPanel2.Enabled = true;
            label4.Text = "Пользователь:";
        }
        void LoadSessions(int userId)
        {
            try
            {
                var ds = dbHelper.GetUserSessions(userId);
                sessions_dgv.Columns.Clear();
                sessions_dgv.DataSource = ds;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            sessions_dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            sessions_dgv.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
        private void add_user_b_Click(object sender, EventArgs e)
        {
            if (!GetLogin(out string login) || !GetPassword(out string password))
            {
                return;
            }
            byte[] HSP = CryptHelp.GetHSP(login, password);
            try
            {
                if (!dbHelper.TryAddUser(login, HSP))
                {
                    MessageBox.Show("Пользователь не добавлен!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            FillUsers();
            add_login_tb.Text = add_password_tb.Text = string.Empty;
            MessageBox.Show("Пользователь добавлен!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        bool GetLogin(out string login)
        {
            login = add_login_tb.Text.Trim();
            if (login.Length == 0)
            {
                MessageBox.Show("Введите логин!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        bool GetPassword(out string password)
        {
            password = add_password_tb.Text.Trim();
            if (password.Length == 0)
            {
                MessageBox.Show("Введите пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void delete_user_b_Click(object sender, EventArgs e)
        {
            if (selectedUserId < 0)
            {
                return;
            }
            try
            {
                if (!dbHelper.TryDeleteUser(selectedUserId))
                {
                    MessageBox.Show("Пользователь не удалён!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            FillUsers();
            ClearSelected();
            MessageBox.Show("Пользователь удалён!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
        }
        void ClearSelected()
        {
            login_tb.Text = id_tb.Text = "-";
            selectedUserId = -1;
            tableLayoutPanel2.Enabled = false;
            users_dgv.ClearSelection();
            sessions_dgv.DataSource = null;
            label4.Text = "Пользователь не выбран";
        }

        private void update_b_Click(object sender, EventArgs e)
        {
            FillUsers();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (sessions_dgv.SelectedRows.Count == 0) return;
            int sessionId =  Convert.ToInt32(sessions_dgv.SelectedRows[0].Cells[0].Value);
            var result = MessageBox.Show("Удалить данные о выбранной сессии?",
                "Подвердите действие",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            if (!dbHelper.TryDeleteUserSession(sessionId))
            {
                MessageBox.Show("Ничего не удалено!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadSessions(selectedUserId);
        }

        private void add_login_tb_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode != Keys.F5)
            {
                return;
            }
            var res = MessageBox.Show("Подвердите действие!", "Отладка", MessageBoxButtons.OKCancel);
            if (res != DialogResult.OK) return;
            _ = new TestAdd(dbHelper).ShowDialog();
            FillUsers();
        }

        private void users_dgv_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode != Keys.Delete
                && e.KeyCode != Keys.Back)
            {
                return;
            }
            var rows = users_dgv.SelectedRows;
            if (rows.Count == 0)
            {
                return;
            }
            var res = MessageBox.Show("Удалить выбранных пользователей?", "Внимание",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;

            int count = 0;
            try
            {
                foreach (DataGridViewRow row in rows)
                {
                    int id = Convert.ToInt32(row.Cells[0].Value);
                    if (dbHelper.TryDeleteUser(id))
                    {
                        ++count;
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (count > 0)
            {
                MessageBox.Show("Удалено пользователей: " + count,
                    "Успешно", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                ClearSelected();
            }
            FillUsers();
        }
    }
}
