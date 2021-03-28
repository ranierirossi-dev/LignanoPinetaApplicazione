using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Cassa;
using Cassa.FormsProgramma;
using Repository.Anagrafiche;
using Repository.Listini;
using Repository.Occupazione;
using Repository.Pacchetti;
using Repository.Mappa;
using Repository.Incassi;
using Repository.Proxy;

namespace Cassa.FormsProgramma.Lsg
{
    public partial class AggiungiSupplementiAVendita : Form
    {
        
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

                VenditaInAtto.MezzaGiornata = VisibilitaBtnPomeridiano;

                infoNominativo1.NominativoCliente = VenditaInAtto.NominativoCliente;

                VenditaInAtto.Dettagli.Clear();
                dataRepeater1.DataSource = VenditaInAtto.DataSourceDettagli;
            } 
        }


        #region eventi personalizzati
        public class VenditaEventArgs : EventArgs
        {
            public Vendita Vendita { get; set; }
            public VenditaEventArgs()
            {
                Vendita = new Vendita();
            }
        }
        public event EventHandler<VenditaEventArgs> VenditaEffettuata;
        #endregion

        //public bool MezzaGiornata { get; set; }
        
        public bool VisibilitaBtnPomeridiano 
        {
            get
            {
                if (Program.PuntoVenditaSelezionato.OrarioMezzaGiornata.TimeOfDay.Subtract(DateTime.Now.TimeOfDay).Seconds < 0)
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

        private Tariffa tariffaStagionale;
       
        private IntervalloGiorni Intervallo 
        {
            get
            {
                return Program.ProxyProgramma.IntervalloFromDate(dtaDal.Value.Date, dtaAl.Value.Date, VenditaInAtto.Stagionale);
            }
        }
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }

        public Posto PostoIndicato { get; set; }
        
        private decimal TariffaBase {get;set;}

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

        private decimal Sconto{
            get 
            { 
                if (cboSconti.SelectedItem==null) return 0;
                return Math.Round(TariffaBase * ((KeyValuePair<string, decimal>)cboSconti.SelectedItem).Value /100,1);
            }
        }

        public AggiungiSupplementiAVendita()
        {
            InitializeComponent();
            InizializzaFinestra();

        }

        private void InizializzaFinestra()
        {
            var sconti = new List<KeyValuePair<string,decimal>>();
            sconti.Add(new KeyValuePair<string,decimal>("- NO -",0));
            
            sconti.Add(new KeyValuePair<string,decimal>("10",10));
            sconti.Add(new KeyValuePair<string, decimal>("15", 15));
            sconti.Add(new KeyValuePair<string,decimal>("20",20));
            sconti.Add(new KeyValuePair<string, decimal>("25", 25));
            sconti.Add(new KeyValuePair<string,decimal>("30",30));
            sconti.Add(new KeyValuePair<string, decimal>("35", 35));
            sconti.Add(new KeyValuePair<string, decimal>("40", 40));
            sconti.Add(new KeyValuePair<string, decimal>("45", 45));
            sconti.Add(new KeyValuePair<string, decimal>("50", 50));
            sconti.Add(new KeyValuePair<string, decimal>("100", 100));
            cboSconti.DisplayMember="Key";
            cboSconti.ValueMember="Value";
            cboSconti.DataSource = sconti;

            var buoni = Program.ProxyProgramma.Buoni.Where(x => !x.Utilizzato).OrderBy(x => x.Codice).ToList();
            buoni.Insert(0, new Buono() { ID = 0, Codice = "- NO -" });
            cboBuoni.DataSource = buoni;

        }

        private void VenditaNormale_Load(object sender, EventArgs e)
        {
            dtaDal.Value = VenditaInAtto.Dal;
            dtaAl.Value = VenditaInAtto.Al;
            lblID.Text = "ID: " + VenditaInAtto.ID.ToString();

            bool a = VisibilitaBtnPomeridiano;
            chkPomeridiano.Checked = VisibilitaBtnPomeridiano;
        }

        private string tipoIncasso = "saldo";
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


        public void ElaboraTariffa(object sender, EventArgs events)
        {
            
            if (VenditaInAtto!=null) dataRepeater1.DataSource = VenditaInAtto.DataSourceDettagli;

            TariffaBase = Program.ProxyProgramma.GetTariffaSupplementoAggiuntivo(Program.ListinoInUso, VenditaInAtto, chkStagionale.Checked, chkPomeridiano.Checked);
            

            lblTariffa.Text = TariffaBase.ToString("n2");
            lblSconto.Text = Sconto.ToString("n2");
            // calcolo degli eventuali sconti
            decimal importoDopoSconto1=0;
            importoDopoSconto1 = TariffaBase - Sconto;

            decimal importoBuono;
            if (cboBuoni.SelectedIndex >= 0)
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
            tipoIncasso = "acconto";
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
        }

        private void BtnSaldoClick(object sender, EventArgs e)
        {
            tipoIncasso = "saldo";
            numIncasso.Value = TariffaCalcolata;
        }
        private void BtnAzzeraIncassoClick(object sender, EventArgs e)
        {
            tipoIncasso = "no incasso";
            numIncasso.Value = 0;
        }
        #endregion

        #region procedura di registrazione della vendita e degli eventuali incassi


        private void BtnConfermaClick(object sender, EventArgs e)
        {
            if (VenditaInAtto.Dettagli.Count == 0) return;
            
            
            #region Controllo Validità dei dati inseriti
            //AVVISI PER L'INCASSO DEGLI IMPORTI
            if (numIncasso.Value == 0)
            {
                if (MessageBox.Show("Procedere con la registrazione?", "Vendita", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.No)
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
            if (numIncasso.Value == 0)
            {
                SalvataggioVenditaConDettagli();
                Vendita x = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);
                Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "supplemento", tipoIncasso, numIncasso.Value, Program.OperatoreAttivo.Nominativo, x.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                Stampa.StampaBolletta.Stampa(VenditaInAtto, "supplemento", numIncasso.Value, x.Dettagli, TariffaBase,0, Sconto, numIncasso.Value);

                // rilascio evento
                if (VenditaEffettuata != null)
                    VenditaEffettuata(this, new VenditaEventArgs() { Vendita = VenditaInAtto });

                Close();
            }
            else
            {
                ModalitaIncassoDenaro frm = new ModalitaIncassoDenaro();
                frm.Distinta = new ModalitaIncassoDenaro.DistintaSingoloIncasso() { TotaleDaIncassare = numIncasso.Value };
                frm.SelectedIncassi += FrmSelectedIncassi;
                frm.ShowDialog();
            }

        }

        /// <summary>
        /// REGISTRAZIONE NEL DATABASE DELLA VENDITA
        /// </summary>
        /// <returns></returns>
        void SalvataggioVenditaConDettagli()
        {
            #region registrazione del dettaglio della vendita
            VenditaInAtto.Dettagli.ForEach(x => x.Vendita = VenditaInAtto);
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto.Dettagli);
            #endregion

            #region registrazione della vendita
            VenditaInAtto.TariffaRilevata += TariffaBase;
            VenditaInAtto.Sconto += Sconto;
            VenditaInAtto.Annotazioni = txtNote.Text;
            VenditaInAtto.Provvisoria = false;
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto);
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
                incasso.TipoIncasso = Program.tiSaldo;
                incasso.ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Single(x => x.ID == 5);
                incasso.Vendita = VenditaInAtto;
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
                VenditaInAtto.Incassi.Add(incasso);
            }
            #endregion
        }

        void FrmSelectedIncassi(object sender, ModalitaIncassoDenaro.IncassiSelezionatiEventArgs e)
        {

            SalvataggioVenditaConDettagli();
            #region registrazione dell'incasso della vendita
            // ORA REGISTRO L'INCASSO DELLA VENDITA
            // REGISTRO UNA VOCE D'INCASSO PER IL BUONO ED UNA PER IL DENARO INCASSATO
            VenditaInAtto.Incassi = new List<Incasso>();
            foreach (Incasso incasso in e.ListaIncassi)
            {
                incasso.Vendita = VenditaInAtto;
                incasso.Operatore = Program.OperatoreAttivo;
                incasso.TipoOperazione = "supplemento";
                incasso.TipoIncasso = Program.tiSaldo;
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
                VenditaInAtto.Incassi.Add(incasso);
            }

            Vendita x = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);




            Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "supplemento", tipoIncasso, numIncasso.Value, Program.OperatoreAttivo.Nominativo,x.DettagliIsProdotto.First().Settore.Zona.Descrizione);
            Stampa.StampaBolletta.Stampa(VenditaInAtto, "supplemento", numIncasso.Value, VenditaInAtto.Dettagli, TariffaBase,0,Sconto,numIncasso.Value);

            #endregion
            // rilascio evento
            if (VenditaEffettuata != null)
                VenditaEffettuata(this, new VenditaEventArgs() { Vendita = VenditaInAtto });

            Close();
        }

        #endregion

        #region gestione dei supplementi

        private void BtnLClick(object sender, EventArgs e)
        {
            DettaglioVendita dv = new DettaglioVendita();
            DateTime mDal;
            DateTime mAl;

            if (VenditaInAtto.Al.Subtract(VenditaInAtto.Dal).Days > 0)
            {
                Program.InputData.MinDate = VenditaInAtto.Dal;
                Program.InputData.MaxDate = VenditaInAtto.Al;
                Program.InputData.Title = "Extra Lettino";
                Program.InputData.Message = "Inserire la data INIZIALE di fruizione del lettino.";
                Program.InputData.DefaultDate = DateTime.Today.Date;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                mDal = Program.InputData.SelectedDate.Value;

                Program.InputData.MinDate = VenditaInAtto.Dal;
                Program.InputData.MaxDate = VenditaInAtto.Al;
                Program.InputData.Title = "Extra Lettino";
                Program.InputData.Message = "Inserire la data FINALE di fruizione del lettino.";
                Program.InputData.DefaultDate = mDal;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                mAl = Program.InputData.SelectedDate.Value;
            }
            else
            {
                mDal = mAl = VenditaInAtto.Dal;
            }

            dv.Dal = mDal;
            dv.Al = mAl;
            dv.Pacchetto = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "l");
            dv.Posizione = Program.ProxyProgramma.Posizioni.Find(x => x.Sigla.ToLower() == "l");

            dv.Vendita = VenditaInAtto;
            dv.Settore = Program.SettoreAttivo;
            dv.InsegnaPosto = "";
            dv.InsegnaPosto2 = "";
            VenditaInAtto.Dettagli.Add(dv);

            ElaboraTariffa(this, EventArgs.Empty);
        }

        private void BtnSClick(object sender, EventArgs e)
        {
            DettaglioVendita dv = new DettaglioVendita();
            DateTime mDal;
            DateTime mAl;

            if (VenditaInAtto.Al.Subtract(VenditaInAtto.Dal).Days > 0)
            {
                Program.InputData.MinDate = VenditaInAtto.Dal;
                Program.InputData.MaxDate = VenditaInAtto.Al;
                Program.InputData.Title = "Extra Sdraio";
                Program.InputData.Message = "Inserire la data INIZIALE di fruizione della Sdraio.";
                Program.InputData.DefaultDate = DateTime.Today.Date;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                mDal = Program.InputData.SelectedDate.Value;

                Program.InputData.MinDate = VenditaInAtto.Dal;
                Program.InputData.MaxDate = VenditaInAtto.Al;
                Program.InputData.Title = "Extra Sdraio";
                Program.InputData.Message = "Inserire la data FINALE di fruizione della Sdraio.";
                Program.InputData.DefaultDate = mDal;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                mAl = Program.InputData.SelectedDate.Value;
            }
            else
            {
                mDal = mAl = VenditaInAtto.Dal;
            }
            dv.Dal = mDal;
            dv.Al = mAl;
            dv.Settore = Program.SettoreAttivo;
            dv.Pacchetto = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "s");
            dv.Posizione = Program.ProxyProgramma.Posizioni.Find(x => x.Sigla.ToLower() == "s");
            dv.Vendita = VenditaInAtto;
            dv.InsegnaPosto = "";
            dv.InsegnaPosto2 = "";
            VenditaInAtto.Dettagli.Add(dv);

            
            ElaboraTariffa(this, EventArgs.Empty);
        }

        #endregion

        private void VenditaStandard_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (VenditaInAtto.Provvisoria && VenditaInAtto.OperatoreCassa.Equals(Program.OperatoreAttivo))
            {
                if (MessageBox.Show("State abbandonando la vendita\nContinuare ?", "Vendita", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
        }

        private void DataRepeater1DrawItem(object sender, Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventArgs e)
        {
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazione).Dettaglio = VenditaInAtto.DataSourceDettagli[e.DataRepeaterItem.ItemIndex];
        }


        #region Tariffa stagionale

        private void BtnRichiamoStagionaleClick(object sender, EventArgs e)
        {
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

        #endregion tariffa stagionale


        private void BtnEliminaServizioClick(object sender, EventArgs e)
        {
            try
            {
                DettaglioVendita dv = VenditaInAtto.Dettagli.Where(x => x.IsAccesorio).Last();
                VenditaInAtto.Dettagli.Remove(dv);
                Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(dv);
                ElaboraTariffa(null, EventArgs.Empty);
            }
            catch (Exception)
            {
                MessageBox.Show("Impossibile eliminare supplementi", "Supplementi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DtaDalValueChanged(object sender, EventArgs e)
        {
            lblGiorni.Text = (dtaAl.Value.Date.Subtract(dtaDal.Value.Date).Days + 1).ToString();
        }

        private void DtaAlValueChanged(object sender, EventArgs e)
        {
            lblGiorni.Text = (dtaAl.Value.Date.Subtract(dtaDal.Value.Date).Days + 1).ToString();
        }

        private void LSClick(object sender, EventArgs e)
        {

            DateTime mDal;
            DateTime mAl;

            if (VenditaInAtto.Al.Subtract(VenditaInAtto.Dal).Days > 0)
            {
                Program.InputData.MinDate = VenditaInAtto.Dal;
                Program.InputData.MaxDate = VenditaInAtto.Al;
                Program.InputData.Title = "Extra Sdraio + Lettino";
                Program.InputData.Message = "Inserire la data INIZIALE di fruizione della Sdraio + Lettino.";
                Program.InputData.DefaultDate = VenditaInAtto.Dal;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                mDal = Program.InputData.SelectedDate.Value;

                Program.InputData.MinDate = VenditaInAtto.Dal;
                Program.InputData.MaxDate = VenditaInAtto.Al;
                Program.InputData.Title = "Extra Sdraio + Lettino";
                Program.InputData.Message = "Inserire la data FINALE di fruizione della Sdraio + Lettino.";
                Program.InputData.DefaultDate = VenditaInAtto.Al;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                mAl = Program.InputData.SelectedDate.Value;
            }
            else
            {
                mDal = mAl = VenditaInAtto.Dal;
            }


            DettaglioVendita dv = new DettaglioVendita();
            dv.Dal = mDal;
            dv.Al = mAl;
            dv.Settore = Program.SettoreAttivo;
            dv.Pacchetto = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "s");
            dv.Posizione = Program.ProxyProgramma.Posizioni.Find(x => x.Sigla.ToLower() == "s");
            dv.Vendita = VenditaInAtto;
            dv.InsegnaPosto = "";
            dv.InsegnaPosto2 = "";
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(dv);
            VenditaInAtto.Dettagli.Add(dv);

            dv = new DettaglioVendita();
            dv.Dal = mDal;
            dv.Al = mAl;
            dv.Settore.ID = -1;
            dv.Pacchetto = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "l");
            dv.Posizione = Program.ProxyProgramma.Posizioni.Find(x => x.Sigla.ToLower() == "l");
            dv.Vendita = VenditaInAtto;
            dv.InsegnaPosto = "";
            dv.InsegnaPosto2 = "";
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(dv);
            VenditaInAtto.Dettagli.Add(dv);

            
            ElaboraTariffa(this, EventArgs.Empty);

        }

        private void ChkPomeridianoCheckedChanged(object sender, EventArgs e)
        {
            VenditaInAtto.MezzaGiornata = chkPomeridiano.Checked;
            ElaboraTariffa(null, EventArgs.Empty);
        }

        private void ChkStagionaleCheckedChanged(object sender, EventArgs e)
        {
            VenditaInAtto.Stagionale = chkStagionale.Checked;
            ElaboraTariffa(null, EventArgs.Empty);
        }


        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTariffa_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (VenditaInAtto.Dettagli.Count == 0) return;


            #region Controllo Validità dei dati inseriti
            //AVVISI PER L'INCASSO DEGLI IMPORTI
            if (numIncasso.Value == 0)
            {
                if (MessageBox.Show("Procedere con la registrazione?", "Vendita", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.No)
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
            
            
            List<Incasso> lista = new List<Incasso>();
                lista.Add(new Incasso() {
                    Buono=new Buono(),
                    Vendita= new Vendita(),
                    Data= DateTime.Today.Date,
                    Importo= numIncasso.Value,
                    Operatore=new Repository.Anagrafiche.Operatore(),
                    ModalitaIncasso= Program.ProxyProgramma.ModalitaIncasso.Single(x=> x.ID==1),
                    TipoIncasso = Program.ProxyProgramma.TipoIncasso.Single(x => x.ID == 1)
                });
                FrmSelectedIncassi(null, new ModalitaIncassoDenaro.IncassiSelezionatiEventArgs() { ListaIncassi = lista });
        }


    }
}
