using ProtocolLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace TCPClient
{
    internal partial class EnterForm : Form
    {
        static bool saveSK;
        Settings settings;
        SessionInfo sessionInfo;
        MainForm mainForm;
        static public string settingsPath = Application.StartupPath + "\\" + Properties.Resources.SettingsFileName;
        static public string sessionInfoPath = Application.StartupPath + "\\" + Properties.Resources.SessionFileName;
        readonly int receiveTimeout = 15_000;
        public EnterForm(Settings settings)
        {
            InitializeComponent();
            this.settings = settings;
            this.sessionInfo = getSessionInfo();
        }
        public EnterForm(): this(getSettings())
        {
        }
        SessionInfo getSessionInfo()
        {
            if (File.Exists(sessionInfoPath))
            {
                saveSK = true;
                try
                {
                    return DataHelp.DeserializeFromFile<SessionInfo>(sessionInfoPath);
                }
                catch (Exception) { }
            }
            else
            {
                saveSK = false;
            }
            return null;
        }
        static Settings getSettings()
        {
            if (File.Exists(settingsPath))
            {
                return DataHelp.DeserializeFromFile<Settings>(settingsPath);
            }
            var settings = getDefaultSettings();
            DataHelp.SerializeToFile(settings, settingsPath);
            return settings;
        }
        public static void DeleteSessionInfo()
        {
            if (File.Exists(sessionInfoPath))
            {
                File.Delete(sessionInfoPath);
            }
        }

        void ShowMain(ClientHelp client, SessionInfo sessionInfo)
        {
            SessionHelp sessionHelp = new SessionHelp(client, sessionInfo);
            login_tb.Clear();
            password_tb.Clear();
            Hide();
            try
            {
                mainForm = new MainForm(sessionHelp);
                if (mainForm.ShowDialog() != DialogResult.Abort)
                {
                    Close();
                    return;
                }
            }
            catch (SocketException)
            {
                MessageBox.Show("Не удалось подключиться к серверу!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            sessionInfo = null;
            Show();
        }
        public void ChangeVisible(bool visible, string login)
        {
            this.Visible = visible;
            if (visible)
            {
                login_tb.Text = login;
                password_tb.Text = "";
                progressBar1.Visible = false;
            }
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            password_tb.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private async void enter_b_Click(object sender, EventArgs e)
        {
            string login = login_tb.Text.Trim();
            string password = password_tb.Text.Trim();
            if (login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ClientHelp client = new ClientHelp(settings, getDevice(), receiveTimeout);

            AuthCode code;
            byte[] SK = null;
            int sessionId = -1;
            progressBar1.Show();
            try
            {
                code = await Task.Run(() => client.TryLogin(login, password, out SK, out sessionId));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                progressBar1.Hide();
                return;
            }
            progressBar1.Hide();

            // Аутентифицирован
            if (code == AuthCode.Success)
            {
                SessionInfo sessionInfo = new SessionInfo(login, sessionId, SK);
                saveSK = checkBox2.Checked;
                if (saveSK)
                {
                    if (!TrySaveSessionKey(sessionInfo))
                    {
                        MessageBox.Show("Данные не сохранены!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                ShowMain(client, sessionInfo);
            }
            else
            {
                MessageBox.Show(explainAuthCode(code), "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static bool TrySaveSessionKey(SessionInfo sessionInfo)
        {
            if (!saveSK) return true;
            try
            {
                DataHelp.SerializeToFile(sessionInfo, sessionInfoPath);
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }
        string explainAuthCode(AuthCode authCode)
        {
            switch (authCode)
            {
                case AuthCode.UserNotFound:
                    return "Пользователь не найден!";
                case AuthCode.UserNotAuthenticated:
                    return "Неверные данные. Проверьте данные и повторите попытку!";
                case AuthCode.ServerNotAuthenticated:
                    return "Сервер не аутентифицирован!";
                default:
                    return "Ошибка данных, полученных от сервера!";
            }
        }
        string getDevice()
        {
            return $"{Environment.MachineName}" +
                $":{Path.GetFileNameWithoutExtension(AppDomain.CurrentDomain.FriendlyName)}";
        }
        static Settings getDefaultSettings()
        {
            return new Settings(Properties.Resources.Host, int.Parse(Properties.Resources.Port));
        }

        private void EnterForm_Load(object sender, EventArgs e)
        {
            if (sessionInfo != null)
            {
                ClientHelp client = new ClientHelp(settings, getDevice(), receiveTimeout);
//проверка актуальности ключа уже здесь client.Request
                ShowMain(client, sessionInfo);
            }
        }
    }
}
