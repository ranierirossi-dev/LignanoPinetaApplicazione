using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Repository.Listini;
using Repository.Occupazione;
using Repository.Mappa;
using Repository;
using Repository.Pacchetti;
using Cassa.Eventi;
using Repository.Incassi;

namespace Cassa.Forms.Default
{
    public partial class RichiestaExtra : Form
    {

        public string TestoPersonalizzato { get; set; }

        #region eventi personalizzati

        public event EventHandler<DettaglioEventArgs> DettaglioSelezionato;
        #endregion

        public DettaglioVendita DettaglioInAtto { get; set; }

        public RichiestaExtra()
        {
            InitializeComponent();
        }

        private void RichiestaServizioDefault_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;

            txtDescrizioneSupplementare.Text = Program.DescrizionePackInVendita;
            
            // inizializzazione dei tag sui bottoni dei servizi
            List<Pacchetto> lPac = Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetPacchetti().Where(x => x.IsExtra || x.IsPack).ToList();
            cboPacchetti.DataSource = lPac;
            cboPacchetti.ValueMember = "ID";
            cboPacchetti.DisplayMember = "PerCombo";

        }

        private void BtnCancelClick(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnConfermaClick(object sender, EventArgs e)
        {

            if (cboPacchetti.Items.Count == 0) return;
            if (cboPacchetti.SelectedIndex == -1) return;

            Pacchetto pac = cboPacchetti.SelectedItem as Pacchetto;

            if (pac.IsPack && txtDescrizioneSupplementare.Text == "")
            {
                txtDescrizioneSupplementare.Focus();
                return;
            }
            if (pac.IsPack && txtDescrizioneSupplementare.Text != "")
            {
                Pack pack = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetInfoPack(txtDescrizioneSupplementare.Text);
                if (pack.Venduto || pack.ID==0)
                {
                    InfoPack frm = new InfoPack
                    {
                        PackToInfo = pack
                    };
                    frm.ShowDialog();
                    return;
                }
            }

            if (DettaglioSelezionato != null)
            {
                if (DettaglioInAtto == null) DettaglioInAtto = new DettaglioVendita();

                DettaglioInAtto.Pacchetto = pac;
                DettaglioInAtto.InsegnaPosto = txtDescrizioneSupplementare.Text;
                DettaglioInAtto.InsegnaPosto2 = txtDescrizioneSupplementare.Text;

                DettaglioSelezionato(this, new DettaglioEventArgs() { Dettaglio = DettaglioInAtto });
            }
            Close();
        }

        private void txtDescrizioneSupplementare_TextChanged(object sender, EventArgs e)
        {
            TestoPersonalizzato = txtDescrizioneSupplementare.Text;
        }
    }
}
