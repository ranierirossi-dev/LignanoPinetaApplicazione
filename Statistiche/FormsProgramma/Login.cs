using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Anagrafiche;
using Repository.Proxy;

namespace Statistiche.Forms.
{
    public partial class Login : Form
    {
        //public PuntoVendita PuntoVendita { get; set; }
        
        public Login()
        {
            InitializeComponent();
        }
        private void Login_Load(object sender, EventArgs e)
        {
            try
            {
                cboPuntoVendita.DisplayMember = "Insegna";
                cboPuntoVendita.DataSource = Program.ProxyProgramma.PuntiVendita;

                if (Properties.Settings.Default.PuntoVendita != "")
                {
                    cboPuntoVendita.Text = Properties.Settings.Default.PuntoVendita;
                }


                if (Properties.Settings.Default.Operatore != "")
                {
                    cboOperatori.Text = Properties.Settings.Default.Operatore;
                }

            }
            catch (Exception exc)
            {

                MessageBox.Show(exc.Message);
                
                MessageBox.Show("Controlalre la configurazione dei punti vendita, compreso quello dell'avvio programma.","Avvio spiaggia", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                Server frm = new Server();
                frm.Show();
            }
        }
        private void Button1Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == (cboOperatori.SelectedItem as Operatore).Password)
            {
                Statistiche frm = new Statistiche();
                Program.PuntoVenditaSelezionato = cboPuntoVendita.SelectedItem as PuntoVendita;
                Program.OperatoreAttivo = cboOperatori.SelectedItem as Operatore;

                this.Hide();
                frm.ShowDialog();
                this.Close();
            }
        }
        private void BtnImpostazioniClick(object sender, EventArgs e)
        {
            Server frm = new Server();
            frm.Show();
        }

        private void cboOperatori_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void cboPuntoVendita_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                cboOperatori.DisplayMember = "nominativo";
                cboOperatori.DataSource = Program.ProxyProgramma.Operatori.Where(x => x.PuntiVendita.Contains(cboPuntoVendita.SelectedItem as PuntoVendita)).ToList();
            }
            catch (Exception)
            {
            }

        }
    }
}
