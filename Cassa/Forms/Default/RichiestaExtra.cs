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

namespace Cassa.Forms.Default
{
    public partial class RichiestaExtra : Form
    {

        #region eventi personalizzati

        public event EventHandler<DettaglioEventArgs> DettaglioSelezionato;
        #endregion

        public DateTime MinDate { get; set; }
        public DateTime MaxDate { get; set; }


        // queste date sono l'inizio e fine della vendita globale
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }
        public Vendita VenditaDaIncludere { get; set; }


        public DettaglioVendita DettaglioInAtto { get; set; }
        private IntervalloGiorni Intervallo
        {
            get
            {
                return Program.ProxyProgramma.IntervalloFromDate(Dal.Date, Al.Date, VenditaDaIncludere.Stagionale);
            }
        }

        public RichiestaExtra()
        {
            InitializeComponent();
        }


        private bool PrimaVolta = true;

        private void RichiestaServizioDefault_Load(object sender, EventArgs e)
        {
            // inizializzazione dei tag sui bottoni dei servizi
            List<Pacchetto> lPac = Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetPacchetti().Where(x => x.IsExtra).ToList();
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

            if (DettaglioSelezionato != null)
            {
                if (DettaglioInAtto == null) DettaglioInAtto = new DettaglioVendita();

                DettaglioInAtto.Pacchetto = pac;
                DettaglioInAtto.InsegnaPosto = "";
                DettaglioInAtto.InsegnaPosto2 = "";

                DettaglioSelezionato(this, new DettaglioEventArgs() { Dettaglio = DettaglioInAtto });
            }
            Close();
        }
    }
}
