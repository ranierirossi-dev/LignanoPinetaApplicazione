using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Cassa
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
            dtaFineStagione.Value = Properties.Settings.Default.FineStagione.Date;
            txtPuntoVendita.Text = Properties.Settings.Default.PuntoVendita;
            txtListino.Text = Properties.Settings.Default.Listino;
            chkScontrino.Checked = Properties.Settings.Default.ScontrinoParlante;
            lblFontGriglia.Font = Properties.Settings.Default.FontGriglia;
            lblFontGriglia.Text = Properties.Settings.Default.FontGriglia.FontFamily.Name;
            txtOperatore.Text = Properties.Settings.Default.Operatore;
        }

        private void BtnOkClick(object sender, EventArgs e)
        {
            //Properties.Settings.Default.ServerSql = txtServer.Text;
            //Properties.Settings.Default.DatabaseSql = txtDatabase.Text;
            //Properties.Settings.Default.UsernameSql = txtUsername.Text;
            //Properties.Settings.Default.PasswordSql = txtPassword.Text;
            //Properties.Settings.Default.FineStagione = dtaFineStagione.Value.Date;
            //Properties.Settings.Default.PuntoVendita = txtPuntoVendita.Text;
            //Properties.Settings.Default.Listino = txtListino.Text;
            //Properties.Settings.Default.ScontrinoParlante = chkScontrino.Checked;
            //Properties.Settings.Default.FontGriglia = lblFontGriglia.Font;
            Properties.Settings.Default.Operatore = txtOperatore.Text;

            Properties.Settings.Default.Save();

            MessageBox.Show("Ora il programma si chiuderà per collegarsi al nuovo server.", "Impostazioni", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Close();
            Application.Exit();
        }

        private void lblFontGriglia_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = lblFontGriglia.Font;
            fontDialog1.FontMustExist = true;
            fontDialog1.ShowDialog();
            lblFontGriglia.Font = fontDialog1.Font;
            lblFontGriglia.Text = lblFontGriglia.Font.FontFamily.Name;
        }
    }
}
