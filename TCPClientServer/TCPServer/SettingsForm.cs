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

namespace TCPServer
{
    public partial class SettingsForm : Form
    {
        string filePath;
        public Settings settings { get; private set; }
        
        public SettingsForm(Settings settings, string filePath)
        {
            InitializeComponent();
            this.filePath = filePath;
            setSettings(settings);
        }
        public SettingsForm(Settings settings) : this(settings, Application.StartupPath + "\\settings.json") { }

        void setSettings(Settings settings)
        {
            host_tb.Text = settings.Host;
            port_nud.Value = settings.Port;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string host = host_tb.Text.Trim();
            if (host.Length == 0 )
            {
                MessageBox.Show("Введите хост!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            settings = new Settings(host, (int)port_nud.Value);
            SaveFile(settings);
            MessageBox.Show("Настройки сохранены!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
        void SaveFile(Settings settings)
        {
            try
            {
                DataHelp.SerializeToFile(settings, filePath);
            }
            catch (Exception)
            {
                MessageBox.Show("Данные не сохранены в файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
