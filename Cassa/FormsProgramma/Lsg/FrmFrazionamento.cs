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
    public partial class FrmFrazionamento : Form
    {

        private List<DettaglioVendita> salvaDettagli = new List<DettaglioVendita>();

        public bool RiFrazionamento 
        { 
            get; 
            set; 
        }
        //public decimal ValorePrecedente { get; set; }

        public decimal Differenza 
        { 
            get
            {
                if (RiFrazionamento)
                    return (TariffaCalcolata  - (vecchiaVendita.TariffaRilevata - vecchiaVendita.Sconto));
                else
                    return (TariffaCalcolata - (vecchiaVendita.TariffaRilevata - vecchiaVendita.Sconto)) + 0;
            } 
        }

        public bool CreaStagionale { get; set; }


        private string tipoIncasso = "saldo";

        private bool incassoSaldo=true;

        DateTime lastDal;
        DateTime lastAl;
        
        private Vendita vecchiaVendita;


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

                vecchiaVendita = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);

                dtaDal.Value = VenditaInAtto.Dal;
                dtaAl.Value = VenditaInAtto.Al;
                lblGiorni.Text = (dtaAl.Value.Date.Subtract(dtaDal.Value.Date).Days + 1).ToString();
                lblID.Text = VenditaInAtto.ID.ToString();
                infoNominativo1.NominativoCliente = VenditaInAtto.NominativoCliente;

                //chkPomeridiano.Checked = VenditaInAtto.MezzaGiornata;

                lastAl = VenditaInAtto.Al;
                lastDal = VenditaInAtto.Dal;

                foreach (DettaglioVendita item in VenditaInAtto.Dettagli)
                {
                    salvaDettagli.Add(item.Clone());
                }

                dataRepeater1.DataSource = null;
                dataRepeater1.DataSource = VenditaInAtto.DataSourceDettagli;
            }
        }

        #region eventi personalizzati
        public event EventHandler<VenditaNormale.VenditaEventArgs> VenditaEffettuata;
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

        // private Tariffa tariffaStagionale;

        // public Operatore OperatoreCassa { get; set; }

        //public Listino Listino { get; set; }

        //public Posizione Posizione { get; set; }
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

        public FrmFrazionamento()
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
            chkPomeridiano.Visible = false;
            if (VenditaInAtto == null)
            {
                Vendita nuovaVendita = new Vendita();
                nuovaVendita.Dal = Dal;
                nuovaVendita.Al = Al;
                nuovaVendita.Provvisoria = true;
                nuovaVendita.Anno = dtaDal.Value.Year;
                nuovaVendita.ProgressivoAnno = 0;
                nuovaVendita.TipoVoce = new TipoVoceDettaglioContratto() { ID = 1 };// posto ombrellone (o cabina)
                nuovaVendita.PuntoVendita = Program.PuntoVenditaSelezionato;
                nuovaVendita.OperatoreCassa = Program.OperatoreAttivo;
                nuovaVendita.NominativoCliente = new Nominativo() { ID = 0 };
                nuovaVendita.ConvenzioneOperatoreTuristico = new Convenzione() { ID = 1 };// CLIENTE PRIVATO
                nuovaVendita.CanalediVendita = new CanaleDiVendita() { ID = 1 };// VENDITA ALLA CASSA
                nuovaVendita.MezzaGiornata = VisibilitaBtnPomeridiano;
                nuovaVendita.IDListino = Program.ListinoInUso.ID;
                nuovaVendita.TariffaRilevata = 0;
                nuovaVendita.Sconto = 0;
                nuovaVendita.Annotazioni = "";
                nuovaVendita.Stagionale = CreaStagionale;

                VenditaInAtto = nuovaVendita;
                Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto);

            }

            dtaDal.ValueChanged += dtaDal_ValueChanged;
            dtaAl.ValueChanged += dtaAl_ValueChanged;
            chkStagionale.Checked = VenditaInAtto.Stagionale;
            //btnAnticipo.Visible=btnAzzeraIncasso.Visible = !RiFrazionamento;
            if (vecchiaVendita != null)
            {
                if (vecchiaVendita.ID != 0)
                {
                    lblImportoVecchio.Text = vecchiaVendita.TotaleLordo.ToString("n2");
                    lblScontoPrecedente.Text = vecchiaVendita.TotaleSconti.ToString("n2");
                    lblIncassiPrecedenti.Text = vecchiaVendita.TotaleIncassi.ToString("n2");
                    lblRimaneDaPagarePrecedente.Text = vecchiaVendita.TotaleDaPagara.ToString("n2");
                }
            }
            else
            {
                lblImportoVecchio.Text = "0";
                lblScontoPrecedente.Text = "0";
                lblIncassiPrecedenti.Text = "0";
                lblRimaneDaPagarePrecedente.Text = "0";
            }
            lstDettagliOriginali.ListaNavigazione(VenditaInAtto.Dettagli);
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



        void dtaAl_ValueChanged_supp(object sender, EventArgs e)
        {

        }

        void dtaAl_ValueChanged(object sender, EventArgs e)
        {
            if (VenditaInAtto != null)
            {
                VenditaInAtto.Al = dtaAl.Value.Date;

                if (VenditaInAtto.DettagliIsProdotto.Count != 0)
                {
                    List<DettaglioVendita> ldvDelete = VenditaInAtto.DettagliIsProdotto.Where(x => x.IsProdotto && x.Dal > dtaAl.Value.Date).ToList();
                    VenditaInAtto.DettagliIsProdotto.RemoveAll(x => x.IsProdotto && x.Dal > dtaAl.Value.Date);
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(ldvDelete);


                    List<DettaglioVendita> ldvEdit= VenditaInAtto.DettagliIsProdotto.Where(x => x.Al == lastAl).ToList();
                    ldvEdit.ForEach(d => d.Al = dtaAl.Value.Date);
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(ldvEdit);

                    lastAl = dtaAl.Value;

                    ElaboraTariffa(null, EventArgs.Empty);
                    if (OverBooking())
                    {
                        MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            lastAl = dtaAl.Value;
        }

        void dtaDal_ValueChanged_supp(object sender, EventArgs e)
        {

        }

        void dtaDal_ValueChanged(object sender, EventArgs e)
        {
            dtaAl.MinDate = dtaDal.Value.Date;
            // AGGIORNO LA DATA DEI FRAZIONAMENTI

            if (VenditaInAtto != null)
            {
                VenditaInAtto.Dal = dtaDal.Value.Date;

                if (VenditaInAtto.DettagliIsProdotto.Count != 0)
                {
                    List<DettaglioVendita> ldvDelete = VenditaInAtto.DettagliIsProdotto.Where(x => x.Al < dtaDal.Value.Date).ToList();
                    VenditaInAtto.DettagliIsProdotto.RemoveAll(x => x.Al < dtaDal.Value.Date);
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(ldvDelete);

                    List<DettaglioVendita> ldvEdit = VenditaInAtto.DettagliIsProdotto.Where(x => x.Dal == lastDal).ToList();
                    ldvEdit.ForEach(d => d.Dal = dtaDal.Value.Date);
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(ldvEdit);


                    lastDal = dtaDal.Value;

                    ElaboraTariffa(null, EventArgs.Empty);
                    if (OverBooking())
                    {
                        MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            lastDal = dtaDal.Value;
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
        private void lblTariffa_DoubleClick(object sender, EventArgs e)
        {
            string strInput = Microsoft.VisualBasic.Interaction.InputBox("Inserire importo della prenotazione.", "Valore prenotazione", TariffaBase.ToString("n2"));
            if (strInput == "") return;
            decimal valore = 0;
            if (decimal.TryParse(strInput.Replace(".", ","), out valore))
            {
                TariffaBase = valore;

                lblTariffa.Text = TariffaBase.ToString("n2");

                
                // calcolo degli eventuali sconti
                decimal importoDopoSconto1 = 0;
                importoDopoSconto1 = TariffaBase - Sconto;

                decimal importoBuono;
                if (cboBuoni.SelectedIndex > 0)
                    importoBuono = (cboBuoni.SelectedItem as Buono).Importo;
                else
                    importoBuono = 0;

                TariffaCalcolata = importoDopoSconto1 - importoBuono;

                if (RiFrazionamento)
                {
                    numIncasso.Value = Differenza;

                    if (VenditaInAtto != null)
                        if (!VenditaInAtto.Saldata)
                            numIncasso.Value = 0;

                    
                    lblTariffa.Text = (Differenza).ToString("n2");
                }
                else
                    numIncasso.Value = TariffaCalcolata;


                lblImportoNuovo.Text = TariffaBase.ToString("n2");
                lblScontoNuovo.Text = Sconto.ToString("n2");
                //lblIncassiNuovo.Text = VenditaInAtto.TotaleIncassi.ToString("n2");
                //lblRimaneNuovo.Text = VenditaInAtto.RimaneDaPagare.ToString("n2");

            }
        }

        public void ElaboraTariffa(object sender, EventArgs events)
        {
            lblTariffa.Text = "0";
            TariffaCalcolata = 0;

            if (VenditaInAtto == null) return;


            if (VenditaInAtto.ID != 0)
            {
                if (VenditaInAtto.Dettagli.Count != 0)
                {
                    foreach (DettaglioVendita item in VenditaInAtto.Dettagli)
                    {
                        Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(item);
                    }
                    Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.RicalcolaImportiVendita(VenditaInAtto.ID);
                    VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);
                }
            }

            TariffaBase = VenditaInAtto.Dettagli.Sum(x => x.ImportoLordo);
            
            // calcolo degli eventuali sconti
            decimal importoDopoSconto1 = 0;
            importoDopoSconto1 = TariffaBase - Sconto;

            decimal importoBuono;
            if (cboBuoni.SelectedIndex > 0)
                importoBuono = (cboBuoni.SelectedItem as Buono).Importo;
            else
                importoBuono = 0;



            if (RiFrazionamento)
            {
                lblImportoDifferenza.Text = "Differenza";

                TariffaCalcolata = importoDopoSconto1 - importoBuono;

                lblTariffa.Text = (TariffaCalcolata - vecchiaVendita.TotaleLordo).ToString("n2");
                numIncasso.Value = (TariffaCalcolata - vecchiaVendita.TotaleLordo);
                
                if (VenditaInAtto != null)
                    if (!VenditaInAtto.Saldata)
                        numIncasso.Value = 0;


                
            }
            else
            {
                lblImportoDifferenza.Text = "Importo";

                TariffaCalcolata = importoDopoSconto1 - importoBuono;
                numIncasso.Value = TariffaCalcolata;
            }

            try
            {
                lblImportoNuovo.Text = TariffaBase.ToString("n2");
                lblScontoNuovo.Text = Sconto.ToString("n2");
                //lblIncassiNuovo.Text = VenditaInAtto.TotaleIncassi.ToString("n2");
                //lblRimaneNuovo.Text = (TariffaCalcolata - VenditaInAtto.TotaleIncassi).ToString("n2");
            }
            catch (Exception)
            {
                lblImportoNuovo.Text = "0";
                lblScontoNuovo.Text = "0";
                //lblIncassiNuovo.Text = "0";
                //lblRimaneNuovo.Text = "0";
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
            decimal valore = 0;

            if (RiFrazionamento)
            {
                if (VenditaInAtto != null)
                {
                    if (VenditaInAtto.Saldata)
                        valore = Differenza;
                    else
                        valore = 0;
                }
                else
                {
                    valore = Differenza;
                }
            }
            else
                valore = TariffaCalcolata;
            
            
            tipoIncasso = "acconto";
            incassoSaldo = false;

            if (valore >= 0 && valore <= 50)
            {
                numIncasso.Value = valore;
            }
            if (valore > 50 && valore <= 250)
            {
                numIncasso.Value = 50;
            }
            if (valore > 250)
            {
                numIncasso.Value = Math.Round(valore * 20 / 100, 1);
                
            }
            LayoutFinestra();
        }

        private void BtnSaldoClick(object sender, EventArgs e)
        {
            decimal valore = 0;

            if (RiFrazionamento)
            {
                if (VenditaInAtto != null)
                {
                    if (VenditaInAtto.Saldata)
                        valore = Differenza;
                    else
                        valore = 0;
                }
                else
                {
                    valore = Differenza;
                }
            }
            else
                valore = TariffaCalcolata;

            
            
            
            tipoIncasso = "saldo";
            incassoSaldo = true;
            numIncasso.Value = valore;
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
            if (VenditaInAtto.Dettagli.Count == 0) return;

            VenditaInAtto.Dal = dtaDal.Value.Date;
            VenditaInAtto.Al = dtaAl.Value.Date;
            if (!VenditaInAtto.SequenzaOccupazioneRispettata)
            {
                MessageBox.Show("Attenzione, la sequenza delle date non è rispettata", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (OverBooking())
            {
                MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);    
                return; 
            }

            #region Controllo Validità dei dati inseriti
            //AVVISI PER L'INCASSO DEGLI IMPORTI
            if (numIncasso.Value == 0)
            {
                if (RiFrazionamento)
                {
                    if (MessageBox.Show("Confermi le modifiche ?", "Modifiche", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.No)
                        return;
                }
                else
                {
                    if (MessageBox.Show("Procedere senza incassare nulla ?", "Vendita", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.No)
                        return;
                }

            }

            //if (numIncasso.Value != 0 && numIncasso.Value != TariffaCalcolata)
            //{
            //    if (MessageBox.Show("Procedere con incasso parziale ?", "Vendita", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
            //        return;
            //}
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
                if (RiFrazionamento)
                {
                    Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "modifiche", tipoIncasso, 0, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                    Stampa.StampaBolletta.Stampa(VenditaInAtto, "modifiche", 0, VenditaInAtto.Dettagli, (TariffaCalcolata - vecchiaVendita.TotaleLordo), 0, 0, numIncasso.Value);
                }
                else
                {
                    Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "prenotazione", tipoIncasso, 0, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                    Stampa.StampaBolletta.Stampa(VenditaInAtto, "prenotazione", 0, VenditaInAtto.Dettagli, TariffaCalcolata, 0, 0, 0);

                }
                if (VenditaEffettuata != null)
                    VenditaEffettuata(this, new VenditaNormale.VenditaEventArgs() { Vendita = VenditaInAtto });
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
            if (RiFrazionamento)
            {
                Program.ClassePerOccupazione.EliminaDettagliDaVendita(VenditaInAtto);
                VenditaInAtto.Dettagli.ForEach(x => x.ID = 0);
            }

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
                incasso.TipoOperazione = "modifiche";
                incasso.TipoIncasso = incassoSaldo ? Program.tiSaldo : Program.tiAcconto;
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
                VenditaInAtto.Incassi.Add(incasso);
            }
            #endregion
            // rilascio evento
            
            if (RiFrazionamento)
            {

                Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "modifiche", tipoIncasso, numIncasso.Value, Program.OperatoreAttivo.Nominativo,VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                Stampa.StampaBolletta.Stampa(VenditaInAtto, "modifiche", numIncasso.Value, VenditaInAtto.Dettagli, numIncasso.Value,0,0,numIncasso.Value);
            }
            else
            {
                if (incassoSaldo)
                {

                    Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "abbonamento", tipoIncasso, numIncasso.Value, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                    Stampa.StampaBolletta.Stampa(VenditaInAtto, "abbonamento", numIncasso.Value, VenditaInAtto.Dettagli, VenditaInAtto.TariffaRilevata, 0, 0, numIncasso.Value);
                }
                else
                {
                    if (tipoIncasso == "acconto")
                    {
                        Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "prenotazione", tipoIncasso, numIncasso.Value, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                        Stampa.StampaBolletta.Stampa(VenditaInAtto, "prenotazione", numIncasso.Value, VenditaInAtto.Dettagli, VenditaInAtto.TariffaRilevata, numIncasso.Value, 0, 0);
                    }
                    else
                    {
                        Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "prenotazione", tipoIncasso, numIncasso.Value, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                        Stampa.StampaBolletta.Stampa(VenditaInAtto, "prenotazione", numIncasso.Value, VenditaInAtto.Dettagli, VenditaInAtto.TariffaRilevata, 0, 0, 0);
                    }
                    
                }
            
            }




            if (VenditaEffettuata != null)
                VenditaEffettuata(this, new VenditaNormale.VenditaEventArgs() { Vendita = VenditaInAtto });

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
                Program.InputData.Title = "Extra Lettino";
                Program.InputData.Message = "Inserire la data INIZIALE di fruizione del lettino.";
                Program.InputData.DefaultDate = Dal;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                dtaDal = Program.InputData.SelectedDate.Value;

                Program.InputData.MinDate = Dal;
                Program.InputData.MaxDate = Al;
                Program.InputData.Title = "Extra Lettino";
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
            dv.Settore = Program.SettoreAttivo;
            dv.InsegnaPosto = "";
            VenditaInAtto.Dettagli.Add(dv);

            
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
                Program.InputData.Title = "Extra Sdraio";
                Program.InputData.Message = "Inserire la data INIZIALE di fruizione della sdraio.";
                Program.InputData.DefaultDate = Dal;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                dtaDal = Program.InputData.SelectedDate.Value;

                Program.InputData.MinDate = Dal;
                Program.InputData.MaxDate = Al;
                Program.InputData.Title = "Extra Sdraio";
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
            dv.Settore = Program.SettoreAttivo;
            dv.Pacchetto = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "s");
            dv.Posizione = Program.ProxyProgramma.Posizioni.Find(x => x.Sigla.ToLower() == "s");
            dv.Vendita = VenditaInAtto;
            dv.InsegnaPosto = "";
            VenditaInAtto.Dettagli.Add(dv);

            
            ElaboraTariffa(this, EventArgs.Empty);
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
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazione).CanEdit = true;
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazione).Dettaglio = VenditaInAtto.DataSourceDettagli[e.DataRepeaterItem.ItemIndex];
            if (!(e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazione).EventoDettaglioModificatoGiaIstanziato)
                (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazione).DettaglioModificato += FrmFrazionamento_DettaglioModificato;


        }

        void FrmFrazionamento_DettaglioModificato(object sender, InfoDettaglioOccupazione.DettaglioEventArgs e)
        {
            ElaboraTariffa(null, EventArgs.Empty);
        }

        private void CancellaUltimoServizio_Click(object sender, EventArgs e)
        {
            try
            {
                List<DettaglioVendita> de = VenditaInAtto.Dettagli.Where(x => x.IsExtra).ToList();
                if (de.Count != 0)
                {
                    VenditaInAtto.Dettagli.Remove(de.Last());
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(de.Last());
                    ElaboraTariffa(null, EventArgs.Empty);
                }
                else
                {
                    List<DettaglioVendita> dv = VenditaInAtto.Dettagli.Where(x => x.IsAccesorio).ToList();
                    if (dv.Count != 0)
                    {
                        Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(dv.Last());
                        VenditaInAtto.Dettagli.Remove(dv.Last());

                        ElaboraTariffa(null, EventArgs.Empty);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Impossibile eliminare supplementi", "Supplementi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void CancellaUltimoFrazionamento_Click(object sender, EventArgs e)
        {
            try
            {
                DettaglioVendita dv = VenditaInAtto.Dettagli.Where(x => x.IsProdotto).Last();

                Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(dv);
                VenditaInAtto.Dettagli.Remove(dv);

                ElaboraTariffa(null, EventArgs.Empty);
            }
            catch (Exception)
            {
                MessageBox.Show("Impossibile eliminare frazionamenti", "Frazionamenti", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            RichiestaServizio frm = new RichiestaServizio();

            List<DettaglioVendita> listaD = new List<DettaglioVendita>();
            listaD = VenditaInAtto.Dettagli.Where(x=> x.IsProdotto).ToList();

            //if (listaD.Count >= 5 && Program.OperatoreAttivo.Nominativo.ToLower() != "viviana") return;

            if (listaD.Count == 0)
            {
                frm.MinDate = dtaDal.Value.Date;
                frm.MaxDate = dtaAl.Value.Date;
            }
            else
            {
                if (listaD.Max(x => x.Al == VenditaInAtto.Al)) return;
                
                frm.MinDate = listaD.Max(x => x.Al).AddDays(1);
                frm.MaxDate = dtaAl.Value.Date;
            }

            frm.VenditaDaIncludere = VenditaInAtto;
            frm.DettaglioSelezionato += frm_DettaglioSelezionata;
            frm.Show();
        }

        void frm_DettaglioSelezionata(object sender, RichiestaServizio.DettaglioEventArgs e)
        {
            e.Dettaglio.Vendita = VenditaInAtto;

            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(e.Dettaglio);
            VenditaInAtto.Dettagli.Add(e.Dettaglio);


            ElaboraTariffa(null, EventArgs.Empty);
            if (OverBooking())
            {
                MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }



        private void chkPomeridiano_CheckedChanged(object sender, EventArgs e)
        {
            VenditaInAtto.MezzaGiornata = chkPomeridiano.Checked;
            ElaboraTariffa(null, EventArgs.Empty);
        }

        private void chkStagionale_CheckedChanged(object sender, EventArgs e)
        {
            VenditaInAtto.Stagionale= chkStagionale.Checked;
            ElaboraTariffa(null, EventArgs.Empty);
        }

        private void lblL_Click(object sender, EventArgs e)
        {

        }

        private void lblTariffa_Click(object sender, EventArgs e)
        {

        }

        private void dataRepeater1_Validating(object sender, CancelEventArgs e)
        {
            try
            {

            }
            catch (Exception)
            {

                
            }
        }

        private void infoDettaglio_Load(object sender, EventArgs e)
        {

        }

        private void AddExtraAccessorio(Vendita v, string siglaPacchetto, string siglaPosizione)
        {
            DettaglioVendita dv = new DettaglioVendita();
            DateTime mDal;
            DateTime mAl;
            mDal = mAl = v.Dal;
            dv.Dal = mDal;
            dv.Al = mAl;
            dv.Pacchetto = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == siglaPacchetto);
            dv.Posizione = Program.ProxyProgramma.Posizioni.Find(x => x.Sigla.ToLower() == siglaPosizione);
            dv.Vendita = v;
            dv.Settore = Program.SettoreAttivo;
            dv.InsegnaPosto = "";
            dv.InsegnaPosto2 = "";

            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(dv);
            v.Dettagli.Add(dv);

            ElaboraTariffa(this, EventArgs.Empty);
        }

        private void btnBraccialetto_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "bra", "s");
        }

        private void btnTSK_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "tsk", "s");
        }

        private void btnCAS001_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas001", "s");
        }

        private void btnCAS007_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas007", "s");
        }

        private void btnCAS014_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas014", "s");
        }

        private void btnCAS030_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas030", "s");
        }

        private void btnCAS056_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas056", "s");
        }

        private void btnCAS142_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas142", "s");
        }

        private void btnTSA_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "tsa", "s");
        }

        private void btnTSH_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "tsh", "s");
        }

        private void btnRD02_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd02", "s");
        }

        private void btnRD1_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd1", "s");
        }

        private void btnRD2_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd2", "s");
        }

        private void btnRD5_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd5", "s");
        }

        private void btnRD10_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd10", "s");
        }

        private void btnRD56_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd56", "s");
        }

        private void btnRD142_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd142", "s");
        }
    }
}
