using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Cassa;
using Cassa.FormsProgramma;
using Cassa.FormsProgramma.LsgModifiche;
using Repository.Anagrafiche;
using Repository.Listini;
using Repository.Occupazione;
using Repository.Pacchetti;
using Repository.Mappa;
using Repository.Incassi;
using Repository.Proxy;

namespace Cassa.FormsProgramma.Lsg
{
    public partial class CambioPosto : Form
    {

        private List<DettaglioVendita> salvaDettagli = new List<DettaglioVendita>();

        public decimal ValorePrecedente { get; set; }
        public bool CreaStagionale { get; set; }
        
        private bool incassoSaldo=true;
        private string tipoIncasso = "saldo";


        DateTime lastDal;
        DateTime lastAl;
        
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
                dtaDal.Value = VenditaInAtto.Dal;
                dtaAl.Value = VenditaInAtto.Al;
                lblGiorni.Text = (dtaAl.Value.Date.Subtract(dtaDal.Value.Date).Days + 1).ToString();
                lblID.Text = VenditaInAtto.ID.ToString();
                infoNominativo1.NominativoCliente = VenditaInAtto.NominativoCliente;

                lastAl = VenditaInAtto.Al;
                lastDal = VenditaInAtto.Dal;

                ValorePrecedente = VenditaInAtto.TariffaRilevata;

                foreach (DettaglioVendita item in VenditaInAtto.Dettagli)
                {
                    salvaDettagli.Add(item.Clone());
                }

                chkStagionale.Checked = CreaStagionale;
                



                dataRepeater1.DataSource = VenditaInAtto.DataSourceDettagli;
            }
        }

        #region eventi personalizzati
        public event EventHandler<EditVendita.VenditaEventArgs> VenditaEffettuata;
        #endregion


        //public bool MezzaGiornata { get; set; }

        public bool VisibilitaBtnPomeridiano
        {
            get
            {
                if ((dtaDal.Value.Date == DateTime.Now.Date) && Program.PuntoVenditaSelezionato.OrarioMezzaGiornata.TimeOfDay.Subtract(DateTime.Now.TimeOfDay).Seconds < 0)
                {
                    chkPomeridiano.Visible = true;
                    return true;
                }
                else
                {
                    chkPomeridiano.Visible = false;
                    return false;
                }
            }
        }

        private IntervalloGiorni Intervallo
        {
            get
            {
                return Program.ProxyProgramma.IntervalloFromDate(dtaDal.Value.Date, dtaAl.Value.Date, VenditaInAtto.Stagionale);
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
            }
        }

        private decimal Sconto
        {
            get
            {
                if (cboSconti.SelectedItem == null) return 0;
                return Math.Round(TariffaBase * ((KeyValuePair<string, decimal>)cboSconti.SelectedItem).Value / 100,1);
            }
        }

        public CambioPosto()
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
            bool A = VisibilitaBtnPomeridiano;
        }

        private void LayoutFinestra()
        {
            btnAnticipo.BackColor = btnAzzeraIncasso.BackColor = btnSaldo.BackColor = SystemColors.Control;

            switch (tipoIncasso.ToLower())
            {
                case "no incasso":
                    btnAzzeraIncasso.BackColor = Color.LightGreen;
                    break;
                case "acconto":
                    btnAnticipo.BackColor = Color.LightGreen;
                    break;
                case "saldo":
                    btnSaldo.BackColor = Color.LightGreen;
                    break;
                default:
                    break;
            }

        }


        
        private bool OverBooking()
        {
            #region controllo overbooking
            foreach (DettaglioVendita dettaglio in VenditaInAtto.Dettagli)
            {
                if (Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.GeneraOverBooking(dettaglio, VenditaInAtto))
                {
                    return true;
                }
            }
            #endregion
            return false;
        }

        public void ElaboraTariffa(object sender, EventArgs events)
        {
            if (VenditaInAtto != null) dataRepeater1.DataSource = VenditaInAtto.DataSourceDettagli;

            TariffaBase = Program.ProxyProgramma.GetTariffa(Program.ListinoInUso, VenditaInAtto);

            lblTariffa.Text = TariffaBase.ToString("n2");
            lblSconto.Text = Sconto.ToString("n2");
            // calcolo degli eventuali sconti
            decimal importoDopoSconto1 = 0;
            importoDopoSconto1 = TariffaBase - Sconto;

            decimal importoBuono;
            if (cboBuoni.SelectedIndex > 0)
                importoBuono = (cboBuoni.SelectedItem as Buono).Importo;
            else
                importoBuono = 0;

            TariffaCalcolata = importoDopoSconto1 - importoBuono;

            if (VenditaInAtto != null)
            {
                if (VenditaInAtto.Saldata)
                    numIncasso.Value = TariffaCalcolata - ValorePrecedente;
                else
                    numIncasso.Value = 0;
            }
            else
            {
                numIncasso.Value = TariffaCalcolata - ValorePrecedente;
            }
        }
        private void LblTariffaDoubleClick(object sender, EventArgs e)
        {
            string strInput = Microsoft.VisualBasic.Interaction.InputBox("Inserire importo della prenotazione.", "Valore prenotazione", TariffaBase.ToString("n2"));
            if (strInput == "") return;
            decimal valore = 0;
            if (decimal.TryParse(strInput.Replace(".", ","), out valore))
            {
                TariffaBase = valore;

                lblTariffa.Text = TariffaBase.ToString("n2");
                lblSconto.Text = Sconto.ToString("n2");
                // calcolo degli eventuali sconti
                decimal importoDopoSconto1 = 0;
                importoDopoSconto1 = TariffaBase - Sconto;

                decimal importoBuono;
                if (cboBuoni.SelectedIndex > 0)
                    importoBuono = (cboBuoni.SelectedItem as Buono).Importo;
                else
                    importoBuono = 0;

                TariffaCalcolata = importoDopoSconto1 - importoBuono;

                if (VenditaInAtto != null)
                {
                    if (VenditaInAtto.Saldata)
                        numIncasso.Value = TariffaCalcolata - ValorePrecedente;
                    else
                        numIncasso.Value = 0;
                }
                else
                {
                    numIncasso.Value = TariffaCalcolata - ValorePrecedente;
                }
            }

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
            incassoSaldo = false;
            
            if (TariffaCalcolata >= 0 && TariffaCalcolata <= 50)
            {
                numIncasso.Value = TariffaCalcolata;
            }
            if (TariffaCalcolata > 50 && TariffaCalcolata <= 250)
            {
                numIncasso.Value = 50;
            }
            if (TariffaCalcolata > 250)
            {
                numIncasso.Value = Math.Round(TariffaCalcolata * 20 / 100, 1);
                
            }
            LayoutFinestra();
        }

        private void BtnSaldoClick(object sender, EventArgs e)
        {
            tipoIncasso = "saldo";
            incassoSaldo = true;
            numIncasso.Value = TariffaCalcolata;
            LayoutFinestra();
        }
        private void BtnAzzeraIncassoClick(object sender, EventArgs e)
        {
            tipoIncasso = "no incasso";
            incassoSaldo = false;
            numIncasso.Value = 0;
            LayoutFinestra();
        }
        #endregion

        #region procedura di registrazione della vendita e degli eventuali incassi


        private void BtnConfermaClick(object sender, EventArgs e)
        {
            
            VenditaInAtto.Dal = dtaDal.Value.Date;
            VenditaInAtto.Al = dtaAl.Value.Date;


            if (!VenditaInAtto.SequenzaOccupazioneRispettata)
            {
                MessageBox.Show("Attenzione, la sequenza delle date non è rispettata", "Cambio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            
            if (VenditaInAtto.Dettagli.Count == 0) return;

            if (OverBooking())
            {
                MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);    
                return; 
            }
            // SE SI TRATTA DI RI-FRAZIONAMENTO, CANCELLO I VECCHI DETTAGLI DAL DATABASE
            //if (RiFrazionamento)
            //    Program.ClassePerOccupazione.EliminaDettagliDaVendita(VenditaInAtto);
            
            #region Controllo Validità dei dati inseriti
            //AVVISI PER L'INCASSO DEGLI IMPORTI
            if (numIncasso.Value == 0)
            {
                if (MessageBox.Show("Stai effettuando un cambio, vuoi procedere?", "Cambio posto", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.No)
                    return;
            }

            if (numIncasso.Value != 0 && numIncasso.Value != TariffaCalcolata)
            {
                if (MessageBox.Show("Procedere con incasso?", "Vendita", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
                    return;
            }
            #endregion

            if (infoNominativo1.NominativoCliente == null)
                infoNominativo1.NominativoCliente = new Nominativo() { ID = 0 };

            // SE L'INCASSO E' != 0 ALLORA LA REGISTRAZIONE DELLA VENDITA E' DELEGATA
            // ALLA PROCEDURA D'INCASSO, ALTRIMENTI LA FACCIO SUBITO IN QUANTO NON SI INCASSA NULLA
            // E NON POTREBBE ENTRARE IN PROCEDURA
            if (numIncasso.Value > 0)
            {
                ModalitaIncassoDenaro frm = new ModalitaIncassoDenaro();
                frm.Distinta = new ModalitaIncassoDenaro.DistintaSingoloIncasso() { TotaleDaIncassare = numIncasso.Value };
                frm.SelectedIncassi += FrmSelectedIncassi;
                frm.ShowDialog();
            }
            else
            {
                SalvataggioVendita();
                //Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "cambio", tipoIncasso, 0, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                Stampa.StampaBolletta.Stampa(VenditaInAtto, "cambio", 0, VenditaInAtto.Dettagli);
                if (VenditaEffettuata != null)
                    VenditaEffettuata(this, new EditVendita.VenditaEventArgs() { Vendita = VenditaInAtto });
                Close();
            }
        }

        /// <summary>
        /// REGISTRAZIONE NEL DATABASE DELLA VENDITA
        /// </summary>
        /// <returns></returns>
        void SalvataggioVendita()
        {
            #region registrazione della vendita
            VenditaInAtto.NominativoCliente = infoNominativo1.NominativoCliente;
            VenditaInAtto.IDListino = Program.ListinoInUso.ID;
            VenditaInAtto.TariffaRilevata = TariffaBase;
            VenditaInAtto.Sconto = Sconto;
            VenditaInAtto.Annotazioni = txtNote.Text;
            VenditaInAtto.Provvisoria = false;
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto);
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
                incasso.TipoIncasso = incassoSaldo ? Program.tiSaldo : Program.tiAcconto; 
                incasso.ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Single(x => x.ID == 5);
                incasso.Vendita = VenditaInAtto;
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
                VenditaInAtto.Incassi.Add(incasso);
            }
            #endregion

            //pulizia dei dettagli precedenti se rifrazionamento
            Program.ClassePerOccupazione.EliminaDettagliDaVendita(VenditaInAtto);
            VenditaInAtto.Dettagli.ForEach(x => x.ID = 0);

            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto.Dettagli);
        
        }

        void FrmSelectedIncassi(object sender, ModalitaIncassoDenaro.IncassiSelezionatiEventArgs e)
        {
            SalvataggioVendita();
            #region registrazione dell'incasso della vendita
            // ORA REGISTRO L'INCASSO DELLA VENDITA
            // REGISTRO UNA VOCE D'INCASSO PER IL BUONO ED UNA PER IL DENARO INCASSATO
            VenditaInAtto.Incassi = new List<Incasso>();
            foreach (Incasso incasso in e.ListaIncassi)
            {
                incasso.Vendita = VenditaInAtto;
                incasso.Operatore = Program.OperatoreAttivo;
                incasso.TipoOperazione = "cambio";
                incasso.TipoIncasso = incassoSaldo ? Program.tiSaldo : Program.tiAcconto;
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
                VenditaInAtto.Incassi.Add(incasso);
            }
            #endregion
            // rilascio evento

            // Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "cambio", tipoIncasso, numIncasso.Value, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
            Stampa.StampaBolletta.Stampa(VenditaInAtto, "cambio", numIncasso.Value, VenditaInAtto.Dettagli);

            VenditaEffettuata?.Invoke(this, new EditVendita.VenditaEventArgs() { Vendita = VenditaInAtto });

            Close();
        }

        #endregion

        private void VenditaStandard_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (VenditaInAtto.Provvisoria)
            {
                if (MessageBox.Show("State abbandonando la vendita, verrà liberato il posto opzionato... \nContinuare ?", "Vendita", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
            else
            {
                if (salvaDettagli!=null)
                    VenditaInAtto.Dettagli = salvaDettagli;
            }

        }

        private void DataRepeater1DrawItem(object sender, Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventArgs e)
        {
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazione).Dettaglio = VenditaInAtto.DataSourceDettagli[e.DataRepeaterItem.ItemIndex];
        }

        private void CancellaUltimoFrazionamento_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime dataCambio;

            Program.InputData.Title = "Cambio";
            Program.InputData.Message = "Selezionare la data di cambio ombrellone.";
            Program.InputData.MinDate = VenditaInAtto.Dal;
            Program.InputData.MaxDate = VenditaInAtto.Al;
            Program.InputData.DefaultDate = DateTime.Today;
            Program.InputData.ShowDialog();

            if (!Program.InputData.SelectedDate.HasValue) return;
            dataCambio = Program.InputData.SelectedDate.Value;

            // RINTRACCIO IL DETTAGLIO SU CUI SI BASA IL CAMBIO
            Vendita v = VenditaInAtto;
            var ldettaglioDaCancellare = v.Dettagli.Where(x => (x.IsProdotto) && (x.Dal <= dataCambio && x.Al >= dataCambio)).ToList();

            if (ldettaglioDaCancellare.Count == 0)
            {
                MessageBox.Show("Attenzione, non risultano dettagli occupazione nella vendita.", "Cambio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (ldettaglioDaCancellare.Count > 1)
            {
                MessageBox.Show("Attenzione, risultano esserci più dettagli occupazione nella vendita.", "Cambio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DettaglioVendita d = ldettaglioDaCancellare[0].Clone();

            RichiestaServizio frmCambio = new RichiestaServizio();
            frmCambio.DettaglioInAtto = d;
            frmCambio.Dal = dataCambio;
            frmCambio.Al = d.Al;
            frmCambio.VenditaDaIncludere = VenditaInAtto;
            frmCambio.DettaglioSelezionato += frmCambio_DettaglioSelezionato;
            frmCambio.ShowDialog();
        }

        void frmCambio_DettaglioSelezionato(object sender, RichiestaServizio.DettaglioEventArgs e)
        {
            // IL CAMBIO PREVEDE LA SOSTITUZIONE DEL SOLO DETTAGLIO INTERESSATO CON QUELLO/ I NUOVO/I

            var dettagli = new List<DettaglioVendita>() { e.Dettaglio} ;
            Vendita venditaPrecedente = VenditaInAtto;

            //ORA FACCIO IL MIX DEI DETTAGLI NUOVI CON I DETTAGLI VECCHI

            // RINTRACCIO IL PRIMO MOVIMENTO CHE CONTIENE LA DATA MINORE DI UN GIORNO RISPETTO AL PRIMO
            // MOVIMENTO CHE VIENE PASSATO DALLA SCHERMATA
            DateTime dataCambio = dettagli.Where(x => x.IsProdotto).Min(x => x.Dal);


            var ldettagliPrecedenti = venditaPrecedente.Dettagli.Where(x => x.IsProdotto && x.Al < dataCambio).ToList();
            var ldettagliSuccessivi = venditaPrecedente.Dettagli.Where(x => x.IsProdotto && x.Dal > dataCambio).ToList();
            var ldettaglioDaCancellare = venditaPrecedente.Dettagli.Where(x => x.IsProdotto && x.Dal <= dataCambio && x.Al >= dataCambio).ToList();
            if (ldettaglioDaCancellare.Count == 0)
            {
                MessageBox.Show("Impossibile completare il cambio", "Cambio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            List<DettaglioVendita> dettagliNuovi = new List<DettaglioVendita>();


            // QUI GESTISCO IL DETTAGLIO CHE CONTIENE LA DATA DEL CAMBIO
            // CI SONO 2 SITUAZIONI, 
            // 1. IL DETTAGLIO HA LE DATE ESATTAMENTE UGUALI AL DETTAGLIO NUOVO E QUINDI VA CANCELLATO
            // 2. IL DETTAGLIO VECCHIO CONTIENE I DETTAGLI NUOVI E VA SPLITTATO, MANTENENDO IL PEZZO PRIMA DELLA DATA DEL CAMBIO

            // SITUAZIONE 1
            if (ldettaglioDaCancellare[0].Dal == dataCambio && ldettaglioDaCancellare[0].Al == dettagli.Where(x => x.IsProdotto).Max(x => x.Al))
            {
                foreach (DettaglioVendita item in ldettaglioDaCancellare)
                {
                    VenditaInAtto.Dettagli.Remove(item);
                }
            }
            else
            {
                ldettaglioDaCancellare[0].Al = dataCambio.AddDays(-1);
                dettagliNuovi.Add(ldettaglioDaCancellare[0]);
            }

            //AGGIUNGO TUTTI I DETTAGLI PRECEDENTI LA DATA DEL CAMBIO
            dettagliNuovi.AddRange(ldettagliPrecedenti.ToList());
            // AGGIUNGO I DETTAGLI RICEVUTI DALLA FUNZIONE DI SCELTA DETTAGLI
            dettagliNuovi.Add(e.Dettaglio);
            // AGGIUNGO I DETTAGLI SUCCESSIVI
            dettagliNuovi.AddRange(ldettagliSuccessivi);

            dettagliNuovi.AddRange(venditaPrecedente.DettagliIsAccessorio);


            // imposto la vendita sui dettagli che sono orfani per definizione
            dettagliNuovi.ForEach(x => x.Vendita = venditaPrecedente);

            venditaPrecedente.Dettagli = dettagliNuovi;


            if (OverBooking())
            {
                MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            ElaboraTariffa(null, EventArgs.Empty);
            //RefreshDataRepeater();

            // TO DO: AGGIUNGERE QUI LA COMPARAZIONE TRA VECCHIA E NUOVA VENDITA PER INCASSARE IL DOVUTO

        }

        private void chkPomeridiano_CheckedChanged(object sender, EventArgs e)
        {
            VenditaInAtto.MezzaGiornata = chkPomeridiano.Checked;
            ElaboraTariffa(null, EventArgs.Empty);
        }

        private void chkStagionale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkStagionale_CheckedChanged_1(object sender, EventArgs e)
        {
            VenditaInAtto.Stagionale = chkStagionale.Checked;
            ElaboraTariffa(null, EventArgs.Empty);

        }


    }
}
