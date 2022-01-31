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
using System.Diagnostics;

namespace Cassa.Forms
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

                Convenzione convInternet = Program.ProxyProgramma.Convenzioni.Find(x => x.Insegna.ToLower() == "internet");
                if (convInternet == null)
                {
                    Convenzione c = new Convenzione()
                    {
                        Insegna = "Internet",
                        RagSoc1 = "Internet",
                        RagSoc2 = "",
                        Colore = System.Drawing.Color.Fuchsia
                    };
                    Program.ProxyProgramma.RepositoryAttivo.RepoAna.Save(c);
                    Program.ProxyProgramma.Convenzioni.Add(c);
                    convInternet = c;
                }







                cboPuntoVendita.DisplayMember = "Insegna";
                cboPuntoVendita.DataSource = Program.ProxyProgramma.PuntiVendita;

                if (Program.configFile.PuntoVendita != "")
                {
                    cboPuntoVendita.Text = Program.configFile.PuntoVendita;
                }


                if (Program.configFile.Operatore != "")
                {
                    cboOperatori.Text = Program.configFile.Operatore;
                }

            }
            catch (Exception exc)
            {

                MessageBox.Show(exc.Message);
                
                MessageBox.Show("Controlalre file di configurazione.","Avvio spiaggia", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                
            }
        }
        private void Button1Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == (cboOperatori.SelectedItem as Operatore).Password)
            {
                ViewMappaGiornaliera frm = new ViewMappaGiornaliera();
                Program.PuntoVenditaSelezionato = cboPuntoVendita.SelectedItem as PuntoVendita;
                Program.OperatoreAttivo = cboOperatori.SelectedItem as Operatore;

                this.Hide();
                frm.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Username / PAssword errate....", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void BtnImpostazioniClick(object sender, EventArgs e)
        {
            Program.ShowConfigFile();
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
