using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Anagrafiche;
using Repository.Listini;
using Repository.Occupazione;
using Repository.Pacchetti;
using Repository.Mappa;
using Repository.Incassi;
using Repository.Proxy;

namespace Cassa.FormsProgramma
{
    public partial class VenditaStandardCopy : Form
    {

        public BindingList<DettaglioVendita> DataSourceDettagli
        {
            get
            {
                BindingList<DettaglioVendita> lista = new BindingList<DettaglioVendita>();
                if (VenditaInAtto != null)
                    VenditaInAtto.Dettagli.ForEach(x => lista.Add(x));
                return lista;
            }
        }

        private Vendita mVendita;
        public Vendita VenditaInAtto
        {
            get
            {
                return mVendita;
            }
            set
            {
                mVendita = value;
                dataRepeater1.DataSource = DataSourceDettagli;
            }
        }

        #region eventi personalizzati
        public event EventHandler<VenditaStandard.VenditaEventArgs> VenditaEffettuata;
        #endregion


        public bool MezzaGiornata { get; set; }

        public bool MezzaGiornataStandard
        {
            get
            {
                if (Program.PuntoVenditaSelezionato.OrarioMezzaGiornata.TimeOfDay.Subtract(DateTime.Now.TimeOfDay).Seconds < 0)
                {
                    lblTariffaPiena.Visible = true;
                    return true;
                }
                else
                {
                    lblTariffaPiena.Visible = false;
                    return false;
                }
            }
        }


        private Tariffa tariffaStagionale;

        // public Operatore OperatoreCassa { get; set; }

        //public Listino Listino { get; set; }

        //public Posizione Posizione { get; set; }
        private IntervalloGiorni Intervallo
        {
            get
            {
                return Program.ProxyProgramma.IntervalloFromDate(dtaDal.Value.Date, dtaAl.Value.Date);
            }
        }
        public DateTime Dal
        {
            get
            {
                return dtaDal.Value.Date;
            }
            set
            {
                dtaDal.Value = value;
            }
        }
        public DateTime Al
        {
            get
            {
                return dtaAl.Value.Date;
            }
            set
            {
                dtaAl.Value = value;
            }
        }

        private decimal TariffaBase { get; set; }

        private decimal tariffacalcolatainterno = 0;
        private decimal TariffaCalcolata
        {
            get
            {
                return tariffacalcolatainterno;
            }
            set
            {
                tariffacalcolatainterno = value;
                lblRimane.Text = TariffaCalcolata.ToString("n2");
            }
        }

        private decimal Sconto
        {
            get
            {
                if (cboSconti.SelectedItem == null) return 0;
                return TariffaBase * ((KeyValuePair<string, decimal>)cboSconti.SelectedItem).Value / 100;
            }
        }

        public VenditaStandardCopy()
        {
            InitializeComponent();
            InizializzaFinestra();
        }

        private void InizializzaFinestra()
        {
            var sconti = new List<KeyValuePair<string, decimal>>();
            sconti.Add(new KeyValuePair<string, decimal>("- NO -", 0));

            sconti.Add(new KeyValuePair<string, decimal>("10", 10));
            sconti.Add(new KeyValuePair<string, decimal>("15", 15));
            sconti.Add(new KeyValuePair<string, decimal>("20", 20));
            sconti.Add(new KeyValuePair<string, decimal>("25", 25));
            sconti.Add(new KeyValuePair<string, decimal>("30", 30));
            sconti.Add(new KeyValuePair<string, decimal>("35", 35));
            sconti.Add(new KeyValuePair<string, decimal>("40", 40));
            sconti.Add(new KeyValuePair<string, decimal>("45", 45));
            sconti.Add(new KeyValuePair<string, decimal>("50", 50));
            sconti.Add(new KeyValuePair<string, decimal>("100", 100));
            cboSconti.DisplayMember = "Key";
            cboSconti.ValueMember = "Value";
            cboSconti.DataSource = sconti;

            var buoni = Program.ProxyProgramma.Buoni.Where(x => !x.Utilizzato).OrderBy(x => x.Codice).ToList();
            buoni.Insert(0, new Buono() { ID = 0, Codice = "- NO -" });
            cboBuoni.DataSource = buoni;
        }

        private void Vendita_Load(object sender, EventArgs e)
        {

            MezzaGiornata = MezzaGiornataStandard;


            dtaDal.ValueChanged += DtaDalValueChanged;
            dtaAl.ValueChanged += DtaAlValueChanged;

            dtaDal.Value = VenditaInAtto.Dal;
            dtaAl.Value = VenditaInAtto.Al;

        }

        public void ElaboraTariffa(object sender, EventArgs events)
        {
            decimal preventivo = 0;
            decimal impSupplementi = 0;

            if (VenditaInAtto == null) return;
            if (VenditaInAtto.Dettagli == null) return;

            if (tariffaStagionale == null)
                preventivo = Program.ProxyProgramma.GetTariffa(Program.ListinoInUso, VenditaInAtto.Dettagli.Where(x => x.Settore.ID != -1).ToList(), Dal, Al, Intervallo, MezzaGiornata);
            else
                preventivo = tariffaStagionale.Importo;

            impSupplementi = Program.ProxyProgramma.GetTariffa(Program.ListinoInUso, VenditaInAtto.Dettagli.Where(x => x.Settore.ID == -1).ToList(), Dal, Al, Intervallo, MezzaGiornata);

            TariffaBase = preventivo + impSupplementi;

            lblTariffa.Text = TariffaBase.ToString("n2");
            // calcolo degli eventuali sconti
            decimal importoDopoSconto1 = 0;
            importoDopoSconto1 = TariffaBase - Sconto;

            decimal importoBuono;
            if (cboBuoni.SelectedIndex != 0)
                importoBuono = (cboBuoni.SelectedItem as Buono).Importo;
            else
                importoBuono = 0;

            TariffaCalcolata = importoDopoSconto1 - importoBuono;

            numIncasso.Value = TariffaCalcolata;

        }

        private void CboScontiSelectedIndexChanged(object sender, EventArgs e)
        {
            ElaboraTariffa(sender, EventArgs.Empty);
        }

        private void CboBuoniSelectedIndexChanged(object sender, EventArgs e)
        {
            ElaboraTariffa(sender, EventArgs.Empty);
        }

        #region bottoni che comandano l'importo all'incasso
        private void BtnAnticipoClick(object sender, EventArgs e)
        {
            numIncasso.Value = TariffaCalcolata * 20 / 100;
        }

        private void BtnSaldoClick(object sender, EventArgs e)
        {
            numIncasso.Value = TariffaCalcolata;
        }
        private void BtnAzzeraIncassoClick(object sender, EventArgs e)
        {
            numIncasso.Value = 0;
        }
        #endregion

        #region procedura di registrazione della vendita e degli eventuali incassi


        private void BtnConfermaClick(object sender, EventArgs e)
        {
            #region Controllo Validità dei dati inseriti
            //AVVISI PER L'INCASSO DEGLI IMPORTI
            if (numIncasso.Value == 0)
            {
                if (MessageBox.Show("Procedere senza incassare nulla?\nQuesto produrrà una prenotazione.", "Vendita", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.No)
                    return;
            }

            if (numIncasso.Value != 0 && numIncasso.Value != TariffaCalcolata)
            {
                if (MessageBox.Show("Procedere con incasso parziale?", "Vendita", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
                    return;
            }
            #endregion

            if (infoNominativo1.NominativoCliente == null)
                infoNominativo1.NominativoCliente = new Nominativo() { ID = 0 };

            // SE L'INCASSO E' != 0 ALLORA LA REGISTRAZIONE DELLA VENDITA E' DELEGATA
            // ALLA PROCEDURA D'INCASSO, ALTRIMENTI LA FACCIO SUBITO IN QUANTO NON SI INCASSA NULLA
            // E NON POTREBBE ENTRARE IN PROCEDURA
            if (numIncasso.Value != 0)
            {
                ModalitaIncassoDenaro frm = new ModalitaIncassoDenaro();
                frm.Distinta = new ModalitaIncassoDenaro.DistintaSingoloIncasso() { TotaleDaIncassare = numIncasso.Value };
                frm.SelectedIncassi += FrmSelectedIncassi;
                frm.ShowDialog();
            }
            else
            {
                AggiornaVendita();
                // rilascio evento
                if (VenditaEffettuata != null)
                    VenditaEffettuata(this, new VenditaStandard.VenditaEventArgs() { Vendita = VenditaInAtto });

                Close();
            }
        }

        /// <summary>
        /// REGISTRAZIONE NEL DATABASE DELLA VENDITA
        /// </summary>
        /// <returns></returns>
        void AggiornaVendita()
        {
            #region registrazione della vendita
            VenditaInAtto.NominativoCliente = infoNominativo1.NominativoCliente;
            VenditaInAtto.MezzaGiornata = MezzaGiornata;
            VenditaInAtto.TariffaRilevata = TariffaBase;
            VenditaInAtto.Sconto = Sconto;
            VenditaInAtto.Annotazioni = txtNote.Text;
            VenditaInAtto.Provvisoria = false;
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto);
            VenditaInAtto.Dettagli.ForEach(x => x.Vendita = VenditaInAtto);
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto.Dettagli);

            #endregion

            #region registro il buono se utilizzato
            if (cboBuoni.SelectedIndex != 0)
            {
                Incasso incasso = new Incasso();
                Buono b = cboBuoni.SelectedItem as Buono;
                b.DataUtilizzo = DateTime.Now;
                b.Utilizzato = true;
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(b);
                incasso.Data = DateTime.Today.Date;
                incasso.Buono = b;
                incasso.DataRegistrazione = DateTime.Now;
                incasso.Importo = b.Importo;
                incasso.Operatore = Program.OperatoreAttivo;
                incasso.TipoIncasso = Program.ProxyProgramma.TipoIncasso.Single(x => x.ID == 1);// INCASSO ALLA CASSAù
                incasso.ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Single(x => x.ID == 5);
                incasso.Vendita = VenditaInAtto;
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
                VenditaInAtto.Incassi.Add(incasso);
            }
            #endregion
        }

        void FrmSelectedIncassi(object sender, ModalitaIncassoDenaro.IncassiSelezionatiEventArgs e)
        {

            AggiornaVendita();
            #region registrazione dell'incasso della vendita
            // ORA REGISTRO L'INCASSO DELLA VENDITA
            // REGISTRO UNA VOCE D'INCASSO PER IL BUONO ED UNA PER IL DENARO INCASSATO
            VenditaInAtto.Incassi = new List<Incasso>();
            foreach (Incasso incasso in e.ListaIncassi)
            {
                incasso.Vendita = VenditaInAtto;
                incasso.Operatore = Program.OperatoreAttivo;
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
                VenditaInAtto.Incassi.Add(incasso);
            }
            #endregion
            // rilascio evento
            if (VenditaEffettuata != null)
                VenditaEffettuata(this, new VenditaStandard.VenditaEventArgs() { Vendita = VenditaInAtto });

            Close();
        }

        #endregion

        #region gestione dei supplementi

        private void LblLMouseClick(object sender, MouseEventArgs e)
        {

            DettaglioVendita dv = new DettaglioVendita();
            DateTime dtaDal;
            DateTime dtaAl;

            if (Al.Subtract(Dal).Days > 0)
            {
                Program.InputData.MinDate = Dal;
                Program.InputData.MaxDate = Al;
                Program.InputData.Title = "Supplemento Lettino";
                Program.InputData.Message = "Inserire la data INIZIALE di fruizione del lettino.";
                Program.InputData.DefaultDate = Dal;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                dtaDal = Program.InputData.SelectedDate.Value;

                Program.InputData.MinDate = Dal;
                Program.InputData.MaxDate = Al;
                Program.InputData.Title = "Supplemento Lettino";
                Program.InputData.Message = "Inserire la data FINALE di fruizione del lettino.";
                Program.InputData.DefaultDate = Al;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                dtaAl = Program.InputData.SelectedDate.Value;
            }
            else
            {
                dtaDal = dtaAl = Dal;
            }

            dv.Dal = dtaDal;
            dv.Al = dtaAl;
            dv.Pacchetto = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "l");
            dv.Posizione = Program.ProxyProgramma.Posizioni.Find(x => x.Sigla.ToLower() == "l");

            dv.Vendita = VenditaInAtto;
            dv.Settore.ID = -1;
            dv.InsegnaPosto = "";
            VenditaInAtto.Dettagli.Add(dv);

            dataRepeater1.DataSource = DataSourceDettagli;
            ElaboraTariffa(this, EventArgs.Empty);
        }

        private void LblSMouseClick(object sender, MouseEventArgs e)
        {
            DettaglioVendita dv = new DettaglioVendita();


            DateTime dtaDal;
            DateTime dtaAl;
            if (Al.Subtract(Dal).Days > 0)
            {
                Program.InputData.MinDate = Dal;
                Program.InputData.MaxDate = Al;
                Program.InputData.Title = "Supplemento Sdraio";
                Program.InputData.Message = "Inserire la data INIZIALE di fruizione della sdraio.";
                Program.InputData.DefaultDate = Dal;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                dtaDal = Program.InputData.SelectedDate.Value;

                Program.InputData.MinDate = Dal;
                Program.InputData.MaxDate = Al;
                Program.InputData.Title = "Supplemento Sdraio";
                Program.InputData.Message = "Inserire la data FINALE di fruizione della sdraio.";
                Program.InputData.DefaultDate = Al;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                dtaAl = Program.InputData.SelectedDate.Value;
            }
            else
            {
                dtaDal = dtaAl = Dal;
            }



            dv.Dal = dtaDal;
            dv.Al = dtaAl;
            dv.Settore.ID = -1;
            dv.Pacchetto = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "s");
            dv.Posizione = Program.ProxyProgramma.Posizioni.Find(x => x.Sigla.ToLower() == "s");
            dv.Vendita = VenditaInAtto;
            dv.InsegnaPosto = "";
            VenditaInAtto.Dettagli.Add(dv);

            dataRepeater1.DataSource = DataSourceDettagli;
            ElaboraTariffa(this, EventArgs.Empty);
        }

        #endregion

        private void LblLSClick(object sender, EventArgs e)
        {

        }

        private void VenditaStandard_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (VenditaInAtto.Provvisoria && VenditaInAtto.OperatoreCassa.Equals(Program.OperatoreAttivo))
            {
                if (MessageBox.Show("State abbandonando la vendita, verrà liberato il posto opzionato... \nContinuare ?", "Vendita", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
                else
                {
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(VenditaInAtto.Dettagli);
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(VenditaInAtto);
                }
            }
        }

        private void DataRepeater1DrawItem(object sender, Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventArgs e)
        {
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazione).Dettaglio = VenditaInAtto.Dettagli[e.DataRepeaterItem.ItemIndex];
        }

        private void LblTariffaPienaClick(object sender, EventArgs e)
        {
            MezzaGiornata = false;
            ElaboraTariffa(null, EventArgs.Empty);
        }

        private void SplitContainer1Panel1Paint(object sender, PaintEventArgs e)
        {

        }

        private void LblRichiamoStagionaliClick(object sender, EventArgs e)
        {
            if (VenditaInAtto.Dettagli.Count == 0) return;
            
            SelezionaStagionale frm = new SelezionaStagionale();
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.Anno = Dal.Year;

            frm.Pacchetto = VenditaInAtto.Dettagli[0].Pacchetto;
            frm.Posizione = VenditaInAtto.Dettagli[0].Posizione;
            frm.TariffaSelezionata += FrmTariffaSelezionata;
            frm.Show();

        }

        void FrmTariffaSelezionata(object sender, SelezionaStagionale.SelectedEventArgs e)
        {
            tariffaStagionale = e.Tariffa;
            ElaboraTariffa(null, EventArgs.Empty);
        }

        private void lblL_Click(object sender, EventArgs e)
        {

        }

        private void LblCancellaUltimoServizioClick(object sender, EventArgs e)
        {
            try
            {
                VenditaInAtto.Dettagli.Remove(VenditaInAtto.Dettagli.Where(x => x.Settore.ID == -1).Last());
                dataRepeater1.DataSource = DataSourceDettagli;
                ElaboraTariffa(null, EventArgs.Empty);
            }
            catch (Exception)
            {
                MessageBox.Show("Impossibile eliminare supplementi", "Supplementi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                VenditaInAtto.Dettagli.Remove(VenditaInAtto.Dettagli.Where(x => x.Settore.ID != -1).Last());
                dataRepeater1.DataSource = DataSourceDettagli;
                ElaboraTariffa(null, EventArgs.Empty);
            }
            catch (Exception)
            {
                MessageBox.Show("Impossibile eliminare supplementi", "Supplementi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            RichiestaServizio frm = new RichiestaServizio();

            List<DettaglioVendita> listaD = new List<DettaglioVendita>();
            listaD = VenditaInAtto.Dettagli.Where(x=> x.Settore.ID != -1).ToList();



            if (listaD.Count == 0)
            {
                frm.Dal = dtaDal.Value.Date;
                frm.Al = dtaAl.Value.Date;
            }
            else
            {
                if (listaD.Max(x => x.Al == VenditaInAtto.Al)) return;
                
                frm.Dal = listaD.Max(x => x.Al).AddDays(1);
                frm.Al = dtaAl.Value.Date;
            }

            frm.DettaglioSelezionata += frm_DettaglioSelezionata;
            frm.Show();
        }

        void frm_DettaglioSelezionata(object sender, RichiestaServizio.DettaglioEventArgs e)
        {
            e.Dettaglio.Vendita = VenditaInAtto;
            VenditaInAtto.Dettagli.Add(e.Dettaglio);
            dataRepeater1.DataSource = DataSourceDettagli;
            ElaboraTariffa(null, EventArgs.Empty);
        }


        private void DtaDalValueChanged(object sender, EventArgs e)
        {

        }

        private void DtaAlValueChanged(object sender, EventArgs e)
        {
            
        }

        private void dtaDal_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtaAl_ValueChanged(object sender, EventArgs e)
        {
            
        }

    }
}
