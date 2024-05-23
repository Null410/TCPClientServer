using ProtocolLib;
using RequestLib;
using System;
using System.Data;
using System.Net.Sockets;
using System.Windows.Forms;
using static ProtocolLib.ServerHelp;

namespace TCPClient
{
    internal partial class SessionsForm : Form
    {
        SessionHelp sessionHelp;
        public SessionsForm(SessionHelp sessionHelp)
        {
            InitializeComponent();
            this.sessionHelp = sessionHelp;
            Text = $"Сессии пользователя \"{sessionHelp.sessionInfo.Login}\"";
        }
        void LoadSessions()
        {
            try
            {
                var authCode = sessionHelp.Request(QueryCode.SessionList, out byte[] responce);
                if (SessionHelp.IsUserFault(authCode))
                {
                    DialogResult = DialogResult.Abort;
                    return;
                }
                DataTable dt = RequestHelp.DataTableFromXMLString(DataHelp.GetString(responce));
                if (dt == null)
                {
                    DialogResult = DialogResult.Abort;
                    return;
                }
                DeleteSetCurrent(dt);
                sessions_dgv.Columns.Clear();
                sessions_dgv.DataSource = dt;
                SetSessionsCount();
            }
            catch (SocketException)
            {
                MessageBox.Show("Не удалось подключиться к серверу!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                return;
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                return;
            }
            sessions_dgv.Columns[0].Visible = false;
            sessions_dgv.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            sessions_dgv.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
        void SetSessionsCount()
        {
            int rowCount = sessions_dgv.Rows.Count;
            count_l.Text = $"Всего других сессий: {rowCount}";
            delete_other_b.Enabled = rowCount != 0;
        }
        void DeleteSetCurrent(DataTable dataTable)
        {
            dataTable.AcceptChanges();
            foreach (DataRow row in dataTable.Rows)
            {
                if (Convert.ToInt32(row.ItemArray[0]) == sessionHelp.sessionInfo.Id)
                {
                    add_date_l.Text = row.ItemArray[1].ToString();
                    device_l.Text = row.ItemArray[2].ToString();
                    app_l.Text = row.ItemArray[3].ToString();
                    row.Delete();
                    break;
                }                   
            }
            dataTable.AcceptChanges();
        }
        private void update_b_Click(object sender, EventArgs e)
        {
            LoadSessions();
        }

        private void sessions_dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            sessions_dgv.ClearSelection();
            delete_selected_b.Enabled = sessions_dgv.SelectedRows.Count != 0;
        }

        private void SessionsList_Load(object sender, EventArgs e)
        {
            LoadSessions();
        }

        private void delete_current_b_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Текущая сессия будет завершена. Удалить данные о текущей сессии?",
                "Подвердите действие", 
                MessageBoxButtons.YesNoCancel, 
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            if (DeleteSessionRequest(sessionHelp.sessionInfo.Id))
            {
                EnterForm.DeleteSessionInfo();
                DialogResult = DialogResult.Abort;
            }
        }

        private void delete_selected_b_Click(object sender, EventArgs e)
        {
            if (sessions_dgv.SelectedRows.Count == 0) return;
            int sessionId = Convert.ToInt32(sessions_dgv.SelectedRows[0].Cells[0].Value);
            var result = MessageBox.Show("Удалить данные о выбранной сессии?",
                "Подвердите действие",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            DeleteSessionRequest(sessionId);
            LoadSessions();
        }

        private void sessions_dgv_SelectionChanged(object sender, EventArgs e)
        {
            delete_selected_b.Enabled = sessions_dgv.SelectedRows.Count != 0;
        }
        bool DeleteSessionRequest(int sessionId)
        {
            try
            {
                byte[] request = RequestHelp.AddCode(BitConverter.GetBytes(sessionId),
                   QueryCode.DeleteSession);
                var authCode = sessionHelp.Request(request, out byte[] responce);
                if (!CheckAuthCode(authCode)) return false;

                if (!BitConverter.ToBoolean(responce, 0))
                {
                    LoadSessions();
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                return false;
            }
            return true;
        }

        private void delete_other_b_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Отключить другие сессии?",
                "Подвердите действие",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            int deletedCount = DeleteOtherSessionRequest(sessionHelp.sessionInfo.Id);
            if (deletedCount < 0) return;

            MessageBox.Show($"Отключено сессий: {deletedCount}",
                "Успешно",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            LoadSessions();
        }
        int DeleteOtherSessionRequest(int sessionId)
        {
            try
            {
                var authCode = sessionHelp.Request(QueryCode.DeleteOtherSessions, out byte[] responce);
                if (!CheckAuthCode(authCode)) return -1;
                return BitConverter.ToInt32(responce, 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                return -1;
            }
        }
        bool CheckAuthCode(AuthCode authCode)
        {
            if (authCode != AuthCode.Success)
            {
                if (SessionHelp.IsUserFault(authCode))
                {
                    DialogResult = DialogResult.Abort;
                }
                else
                {
                    MessageBox.Show("Ошибка при выполнении запроса!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LoadSessions();
                }
                return false;
            }
            return true;
        }
    }
}
