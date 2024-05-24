using ProtocolLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace TCPServer
{
    public partial class TestAdd : Form
    {
        DBHelper dbHelper;
        public TestAdd(DBHelper dbHelper)
        {
            InitializeComponent();
            this.dbHelper = dbHelper;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string tmp = textBox1.Text.Trim();
            if (tmp.Length == 0 ) return;
            int index = (int)numericUpDown1.Value;
            int n = (int)numericUpDown2.Value;
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                string login = tmp + index++;
                byte[] HSP = CryptHelp.GetHSP(login, login);
                if (dbHelper.TryAddUser(login, HSP))
                {
                    ++count;
                }
            }
            MessageBox.Show("Добавлено пользователей: " +  count,
                "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
    }
}
