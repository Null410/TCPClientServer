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
    }
}
