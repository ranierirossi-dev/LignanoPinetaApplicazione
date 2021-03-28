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

namespace Cassa.Forms.Lsg
{
    public partial class RichiestaServizioDefault : Form
    {

        #region eventi personalizzati
        public class DettaglioEventArgs : EventArgs
        {
            public DettaglioVendita Dettaglio { get; set; }
            public DettaglioEventArgs()
            {
                Dettaglio = new DettaglioVendita();
            }
        }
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

        public RichiestaServizioDefault()
        {
            InitializeComponent();
        }




        private void RichiestaServizioDefault_Load(object sender, EventArgs e)
        {
            // inizializzazione dei tag sui bottoni dei servizi

            List<Pacchetto> lPac = Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetPacchetti().Where(x => x.IsProdotto).ToList();
            cboPacchetti.DataSource = lPac;
            cboPacchetti.ValueMember = "ID";
            cboPacchetti.DisplayMember = "PerCombo";
            


            cboSettore.DisplayMember = "DescrizioneCompleta";
            cboSettore.DataSource = Program.PuntoVenditaSelezionato.Settori;
            cboSettore.ValueMember = "ID";



            //if (DateTime.Today <= Program.configFile.InizioStagione)
            //{
                MinDate = Program.configFile.InizioStagione;
            //}
            //else
            //{
            //    MinDate = DateTime.Today;
            //}



            MaxDate = new DateTime(Program.configFile.FineStagione.Year + 1, 12, 31);

            dtaDal.ValueChanged += DtaDalValueChanged;
            dtaDal.ValueChanged += CambioParametri;
            dtaAl.ValueChanged += CambioParametri;


            if (DettaglioInAtto == null)
            {
                CambioParametri(null, EventArgs.Empty);
                return; 
            }

            dtaDal.Value = DettaglioInAtto.Dal;
            dtaAl.Value = DettaglioInAtto.Al;

            try
            {
                dtaDal.MaxDate = MaxDate;
                dtaAl.MaxDate = MaxDate;
                dtaDal.MinDate = MinDate;
                dtaAl.MinDate = MinDate;
            }
            catch (Exception)
            {

            }


            cboPacchetti.SelectedValueChanged += CambioParametri;
            cboSettore.SelectedValueChanged += CambioParametri;



            cboSettore.SelectedItem = DettaglioInAtto.Settore;

            if (DettaglioInAtto.Pacchetto != null)
            {
                try
                {
                    cboPacchetti.FindStringExact(DettaglioInAtto.Pacchetto.PerCombo);
                }
                catch (Exception)
                {
                }
            }


            CambioParametri(null, EventArgs.Empty);


        }


        void DtaDalValueChanged(object sender, EventArgs e)
        {
            dtaAl.MinDate = dtaDal.Value.Date;
        }

        void CambioParametri(object sender, EventArgs e)
        {
            ImpostaPostiLiberi();
            try
            {
                cboPacchetti.SelectedValue = DettaglioInAtto.Pacchetto.ID;
                cboImpianto.Text = DettaglioInAtto.InsegnaPosto2;
            }
            catch (Exception)
            {

            }
        }

        private void ImpostaPostiLiberi()
        {
            List<Posto> lista = Program.ClassePerOccupazione.GetPostiLiberi(dtaDal.Value.Date, dtaAl.Value.Date, cboSettore.SelectedItem as Settore, VenditaDaIncludere);

            try
            {
                cboImpianto.DisplayMember = "Insegna2";

                List<Posto> filtrata;
                if (txtCerca.Text == "")
                { filtrata = lista; }
                else
                { filtrata = lista.Where(x => x.Riga.ToString() == txtCerca.Text).ToList(); }
                
                cboImpianto.DataSource = filtrata;
            }
            catch (Exception)
            {
                cboImpianto.DataSource = null;
                throw;
            }
        }

        private void BtnCancelClick(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnConfermaClick(object sender, EventArgs e)
        {
            if (cboPacchetti.Items.Count == 0) return;
            if (cboPacchetti.SelectedIndex == -1) return;
            if (cboImpianto.Items.Count == 0) return;
            if (cboImpianto.SelectedIndex== -1) return;

            Posto p = cboImpianto.SelectedItem as Posto;
            Pacchetto pac = cboPacchetti.SelectedItem as Pacchetto;


            if (DettaglioSelezionato != null)
            {
                if (DettaglioInAtto == null) DettaglioInAtto = new DettaglioVendita();

                DettaglioInAtto.Dal = dtaDal.Value.Date;
                DettaglioInAtto.Al = dtaAl.Value.Date;
                DettaglioInAtto.Settore = cboSettore.SelectedItem as Settore;
                DettaglioInAtto.Pacchetto = pac;
                DettaglioInAtto.InsegnaPosto = p.Insegna;
                DettaglioInAtto.InsegnaPosto2 = p.Insegna2;
                DettaglioInAtto.Posizione = p.Posizione;
                DettaglioInAtto.Riga = p.Riga;
                DettaglioInAtto.Colonna = p.Colonna;

                DettaglioSelezionato(this, new DettaglioEventArgs() { Dettaglio = DettaglioInAtto });
            }
            Close();
        }

        private void cboSettore_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Settore s = cboSettore.SelectedItem as Settore;
                CambioParametri(null, null);
            }
            catch (Exception)
            {
                MessageBox.Show("Eccezione sulla cboSettore_SelectedIndex");
            }
        }

        private void txtCerca_TextChanged(object sender, EventArgs e)
        {
            CambioParametri(null, null);
        }

        private void cboImpianto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
