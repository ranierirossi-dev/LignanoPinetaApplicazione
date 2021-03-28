using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LisaGest
{
    public partial class Server : Form
    {
        public Server()
        {
            InitializeComponent();
        }

        private void Server_Load(object sender, EventArgs e)
        {
            txtServer.Text = Properties.Settings.Default.ServerSql;
            txtDatabase.Text = Properties.Settings.Default.DatabaseSql;
            txtUsername.Text = Properties.Settings.Default.UsernameSql;
            txtPassword.Text = Properties.Settings.Default.PasswordSql;
        }

        private void BtnOkClick(object sender, EventArgs e)
        {
            Properties.Settings.Default.ServerSql = txtServer.Text;
            Properties.Settings.Default.DatabaseSql = txtDatabase.Text;
            Properties.Settings.Default.UsernameSql = txtUsername.Text;
            Properties.Settings.Default.PasswordSql = txtPassword.Text;
            Properties.Settings.Default.Save();

            MessageBox.Show("Ora il programma si chiuderà per collegarsi al nuovo server.","Impostazioni", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            Close();
            Application.Exit();
        }
    }
}
