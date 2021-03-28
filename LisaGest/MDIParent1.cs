using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DrBeachAdmin.Anagrafiche;
using DrBeachAdmin.Mappa;
using DrBeachAdmin.Listini;
using Repository.Anagrafiche;
using Repository.ManagerArchivi;

namespace DrBeachAdmin
{
    public partial class MDIParent1 : Form
    {
        public MDIParent1()
        {
            InitializeComponent();
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            AlberoAnagrafiche frm = new AlberoAnagrafiche();
            frm.MdiParent = this;
            frm.Show();
        }

        private void ShowServer(object sender, EventArgs e)
        {
            Program.ShowConfigFile();
        }

        private void ShowListini(object sender, EventArgs e)
        {
            AlberoTariffe frm = new AlberoTariffe();
            frm.MdiParent = this;
            frm.Show();
        }

        private void ShowMappa(object sender, EventArgs e)
        {
            AlberoMappa frm = new AlberoMappa();
            frm.MdiParent = this;
            frm.Show();
        }
        
        
        
        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MDIParent1_Load(object sender, EventArgs e)
        {

        }

        private async void zzzToolStripMenuItem_Click(object sender, EventArgs e)
        {

            //await new TestAzure.QueryWs().RegistraUtente(new TestAzure.AccountRegistration() { Email = "ranieri@gmail.com", Password = "Ranieri1968!", ConfirmPassword = "Ranieri1968!" });
            //await new TestAzure.QueryWs().RegistraUtente(new TestAzure.AccountRegistration() { Email = "istes/linda.sacilotto@gmail.com", Password = "Linda1979!", ConfirmPassword = "Linda1979!" });

            var token = await new TestAzure.QueryWs().GetToken(new TestAzure.TokenRequest() { username = "istes/linda.sacilotto@gmail.com", password = "Linda1979!", grant_type = "password" });

            List<Operatore> listaO = (List<Operatore>)(await new TestAzure.QueryWs().Lista<List<Operatore>>(token));
            List<Convenzione> listaC = (List<Convenzione>)(await new TestAzure.QueryWs().Lista<List<Convenzione>>(token));
            
        }

        private void testDllEurosystemToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        void frm_SelPunto(object sender, ElencoPuntiVendita.SelectedPuntoVendita e)
        {


        }

        private void chiusuraSingoloUfficioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ElencoPuntiVendita frm = new ElencoPuntiVendita();
            frm.SelPunto += frm_SelPunto;
            frm.Show();
        }

        private void statisticheToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Statistiche.GrigliaStatistica frm = new Statistiche.GrigliaStatistica();
            frm.Show();
        }
    }
}
