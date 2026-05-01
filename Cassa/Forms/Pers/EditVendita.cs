using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Repository.Anagrafiche;
using Repository.Occupazione;
using Repository.Pacchetti;
using Repository.Mappa;
using Repository.Incassi;
using Cassa.Forms;
using Cassa.Forms.Lsg;
using Crud;
using Repository.ManagerArchivi;
using System.Runtime.InteropServices;
using System.ComponentModel.Design.Serialization;
using System.Web.UI;
using Cassa.Eventi;
using System.Configuration;

namespace Cassa.Forms.Pers
{
    public partial class EditVendita : Form
    {
        #region Variabili della Form


        // bool SottoscrittoEventoDettagli = false;


        DettaglioVendita SplitInProgress;

        bool primaAssegnazione = true;
        bool chiudiPure = false;


        public Convenzione ConvenzioneDaImpostare { get; set; }
        public string TipoOperazione { get; set; }
        public string TipoIncasso { get; set; }
        public string ModalitaIncasso { get; set; }


        private string SaveTipoOperazione { get; set; }
        private string SaveTipoIncasso { get; set; }
        private string SaveModalitaIncasso { get; set; }
        private decimal SaveDebitoInChiusuraPratica { get; set; }
        private decimal SaveDebitoInAperturaPratica { get; set; }
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }

        private Vendita mVendita;
        public Vendita VenditaInAtto
        {
            get { return mVendita; }
            set
            {
                mVendita = value;
                MostraVendita();
            }
        }

        /// <summary>
        /// Popola la UI con i dati di mVendita.
        /// Chiamabile dopo modifiche (cauzione, cambio convenzione, save) senza dover riassegnare VenditaInAtto.
        /// </summary>
        private void MostraVendita()
        {
            if (mVendita == null) return;

            if (primaAssegnazione)
            {
                SaveDebitoInAperturaPratica = mVendita.TotaleDaPagare;
                SaveDebitoInChiusuraPratica = SaveDebitoInAperturaPratica;
                primaAssegnazione = false;
            }

            if (mVendita.DataSourceDettagli == null) return;

            dataRepeater1.DataSource = mVendita.DataSourceDettagli;
            dataRepeaterIncassi.DataSource = mVendita.Incassi;
            importiVendita1.Vendita = mVendita;
            infoNominativo1.NominativoCliente = mVendita.NominativoCliente;
            txtNote.Text = mVendita.Annotazioni;
            dtaOpzione.Value = mVendita.DataScadenzaPreventivo;
        }
        public Vendita VenditaOriginale { get; set; }

        #endregion

        #region eventi personalizzati

        public event EventHandler<VenditaEventArgs> VenditaEffettuata;
        public event EventHandler<EventArgs> AzzeraVoucher;
        public event EventHandler<VenditaEventArgs> OpenVendita;
        #endregion


        public EditVendita()
        {
            InitializeComponent();
            TipoIncasso = "";
        }

        private void SetDalAl()
        {
            if (VenditaInAtto.Dettagli.Count != 0)
            {
                Dal = VenditaInAtto.Dettagli.Min(x => x.Dal);
                Al = VenditaInAtto.Dettagli.Max(x => x.Al);
            }
            else
            {
                Dal = Program.configFile.InizioStagione;
                Al = Program.configFile.FineStagione;
            }
            VenditaInAtto.Dal = Dal;
            VenditaInAtto.Al = Al;
        }

        private void EditVendita_Load(object sender, EventArgs e)
        {
            infoNominativo1.NominativoGenerico = Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetNominativoGenerico()[0];
            infoNominativo1.SelectedNominativo += InfoNominativo1_SelectedNominativo;

            importiVendita1.RichiamaConvenzione += ImportiVendita1_RichiamaConvenzione;



            cboRicaricaDoccia.Items.Clear();
            Pacchetto p = new Pacchetto() { Sigla = "- ricarica -", Descrizione = "- ricarica -" };
            cboRicaricaDoccia.Items.Add(p);
            string stringaList = ConfigurationManager.AppSettings["DocciaList"];
            string[] docciaArray = stringaList.Split(',');
            // Salvare in una lista
            List<string> docciaList = docciaArray.ToList();
            foreach (string valore in docciaList)
            {
                try
                {
                    cboRicaricaDoccia.Items.Add(Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == valore.ToLower()));

                }
                catch (Exception ex)
                {
                    LogErrore.Salva(ex, "EditVendita.Load: caricamento cboRicaricaDoccia per sigla='" + valore + "'");
                }
            }

            cboRicaricaDoccia.DisplayMember = "Descrizione";
            cboRicaricaDoccia.ValueMember = "Sigla";
            cboRicaricaDoccia.SelectedIndex = 0;


            cboFashion.Items.Clear();
            Pacchetto f = new Pacchetto() { Sigla = "- abbigliamento -", Descrizione = "- abbigliamento -" };
            cboFashion.Items.Add(f);
            string stringaListF = ConfigurationManager.AppSettings["FashionList"];
            string[] fashionArray = stringaListF.Split(',');
            // Salvare in una lista
            List<string> fashionList = fashionArray.ToList();
            foreach (string valore in fashionList)
            {
                try
                {
                    cboFashion.Items.Add(Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == valore.ToLower()));
                }
                catch (Exception ex)
                {
                    LogErrore.Salva(ex, "EditVendita.Load: caricamento cboFashion per sigla='" + valore + "'");
                }
            }
            cboFashion.DisplayMember = "Descrizione";
            cboFashion.ValueMember = "Sigla";
            cboFashion.SelectedIndex = 0;

            try
            {
                VenditaOriginale = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);
            }
            catch (Exception ex)
            {
                LogErrore.Salva(ex, "EditVendita.Load: GetSingolaVendita ID=" + (VenditaInAtto != null ? VenditaInAtto.ID.ToString() : "null"));
            }
            LayoutFinestra();
            AggiornaInfoCauzione();
        }

        private void AggiornaInfoCauzione()
        {
            if (VenditaInAtto == null || VenditaInAtto.ImportoCauzione <= 0)
            {
                lblInfoCauzione.Visible = false;
                lblInfoCauzione.Text = "";
                resoCauzioneToolStripMenuItem.Enabled = false;
                cauzioneToolStripMenuItem.Enabled = true;
                return;
            }

            string opCauz = VenditaInAtto.OperatoreCauzione != null && VenditaInAtto.OperatoreCauzione.ID != 0
                ? (Program.ProxyProgramma.Operatori.Find(x => x.ID == VenditaInAtto.OperatoreCauzione.ID)?.Nominativo ?? VenditaInAtto.OperatoreCauzione.ID.ToString())
                : "";

            if (VenditaInAtto.CauzioneResa)
            {
                string opReso = VenditaInAtto.OperatoreResoCauzione != null && VenditaInAtto.OperatoreResoCauzione.ID != 0
                    ? (Program.ProxyProgramma.Operatori.Find(x => x.ID == VenditaInAtto.OperatoreResoCauzione.ID)?.Nominativo ?? VenditaInAtto.OperatoreResoCauzione.ID.ToString())
                    : "";
                lblInfoCauzione.Text = string.Format("Reso alle {0:HH:mm} {1}", VenditaInAtto.DataOraResoCauzione, opReso);
                lblInfoCauzione.ForeColor = System.Drawing.Color.DarkGreen;
                cauzioneToolStripMenuItem.Enabled = true;
                resoCauzioneToolStripMenuItem.Enabled = false;
            }
            else
            {
                lblInfoCauzione.Text = string.Format("€ {0:N2} {1}", VenditaInAtto.ImportoCauzione, opCauz);
                lblInfoCauzione.ForeColor = System.Drawing.Color.DarkRed;
                cauzioneToolStripMenuItem.Enabled = false;
                resoCauzioneToolStripMenuItem.Enabled = true;
            }
            lblInfoCauzione.Visible = true;
        }

        private void cauzioneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (VenditaInAtto == null || VenditaInAtto.ID == 0)
            {
                MessageBox.Show(this, "Salvare la vendita prima di registrare una cauzione.", "Cauzione", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (VenditaInAtto.HaCauzioneAttiva)
            {
                MessageBox.Show(this, "Esiste già una cauzione attiva su questa vendita. Effettuare prima il reso.", "Cauzione", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var frm = new InputCauzione(0m, "Registra cauzione"))
            {
                if (frm.ShowDialog(this) != DialogResult.OK) return;

                VenditaInAtto.ImportoCauzione = frm.Importo;
                VenditaInAtto.DataOraCauzione = DateTime.Now;
                VenditaInAtto.OperatoreCauzione = Program.OperatoreAttivo ?? new Operatore() { ID = 0 };
                VenditaInAtto.DataOraResoCauzione = new DateTime(1899, 12, 31);
                VenditaInAtto.OperatoreResoCauzione = new Operatore() { ID = 0 };

                Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto);
                AggiornaInfoCauzione();
                VenditaEffettuata?.Invoke(this, new VenditaEventArgs() { Vendita = VenditaInAtto });
            }
        }

        private void resoCauzioneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (VenditaInAtto == null || !VenditaInAtto.HaCauzioneAttiva)
            {
                MessageBox.Show(this, "Nessuna cauzione attiva da rendere.", "Reso cauzione", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string msg = string.Format("Confermi il reso della cauzione di € {0:N2} ?", VenditaInAtto.ImportoCauzione);
            if (MessageBox.Show(this, msg, "Reso cauzione", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            VenditaInAtto.DataOraResoCauzione = DateTime.Now;
            VenditaInAtto.OperatoreResoCauzione = Program.OperatoreAttivo ?? new Operatore() { ID = 0 };
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto);
            AggiornaInfoCauzione();
            VenditaEffettuata?.Invoke(this, new VenditaEventArgs() { Vendita = VenditaInAtto });
        }

        private void ImportiVendita1_RichiamaConvenzione(object sender, EventArgs e)
        {
            SelezionaConvenzione frm = new SelezionaConvenzione();
            frm.Owner = this;
            frm.ConvenzioneSelezionata += Frm_ConvenzioneSelezionata;
            frm.Show();
        }

        private void Frm_ConvenzioneSelezionata(object sender, SelezionaConvenzione.SelectedEventArgs e)
        {
            VenditaInAtto.ConvenzioneOperatoreTuristico = e.Convenzione;
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto);
            importiVendita1.Vendita = VenditaInAtto;
            VenditaEffettuata?.Invoke(this, new VenditaEventArgs() { Vendita = VenditaInAtto });
        }

        private void InfoNominativo1_SelectedNominativo(object sender, InfoNominativo.SelectedNominativoEventArgs e)
        {
            VenditaInAtto.NominativoCliente = e.Nominativo;
            SalvaVenditaInAtto();
        }

        private void LayoutFinestra()
        {
            lblAttenzione.Visible = false;

            if (VenditaInAtto == null) return;


            if (DateTime.Today.Year != VenditaInAtto.Dal.Year)
            {
                lblAttenzione.Text = VenditaInAtto.Dal.Year.ToString();
                lblAttenzione.Visible = true;
            }

            ToolTip toolTip = new ToolTip()
            {
                IsBalloon = true,
                ToolTipIcon = ToolTipIcon.Info,
                ToolTipTitle = "DR - Beach",
                ShowAlways=false
            };
            toolTip.SetToolTip(btnProdotti, "Aggiunge prodotti - ombrellone cabina ecc ecc - \nalla vendita corrente");
            toolTip.SetToolTip(btnAnticipo, "Regstra un incasso caparra per la vendita corrente.");
            toolTip.SetToolTip(btnSaldo, "Regstra un incasso a saldo per la vendita corrente.");

            toolTip.SetToolTip(btnLR, "Lettino in riva.");

            toolTip.SetToolTip(btnL, "Lettino supplementare all'ombrellone.");
            toolTip.SetToolTip(btnS, "Sdraio supplementare all'ombrellone.");

            toolTip.SetToolTip(btnCAS001, "Cassaforte supplementare all'ombrellone.");
            toolTip.SetToolTip(btnCAS007, "Cassaforte supplementare all'ombrellone.");
            toolTip.SetToolTip(btnCAS014, "Cassaforte supplementare all'ombrellone.");
            toolTip.SetToolTip(btnCAS030, "Cassaforte supplementare all'ombrellone.");
            toolTip.SetToolTip(btnCAS056, "Cassaforte supplementare all'ombrellone.");
            toolTip.SetToolTip(btnCAS142, "Cassaforte supplementare all'ombrellone.");



            if (Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetNumeroSaldi(VenditaInAtto.ID) >= 1)
            {
                btnAnticipo.Visible = false;
            }



            if (VenditaInAtto.Stornata || VenditaInAtto.Chiusa)
            {
                btnProdotti.Visible = false;
                grpAccessori.Visible = false;
                grpExtra.Visible = false;

                dataRepeater1.Enabled = false;
                dataRepeaterIncassi.Enabled = false;

                panelinoPreventivo.Visible = false;
                panelModalitaIncasso.Visible = false;
                this.BackColor = Color.Orange;
                return;
            }


            // DECIDO VISIBILITA' DEI BOTTONI A SECONDA DELLA PRESENZA O MENO DI PAGAMENTI
            switch (VenditaInAtto.StatoVendita)
            {
                case Vendita.EnumStatoVendita.PreventivoValido:
                case Vendita.EnumStatoVendita.PreventivoInScadenzaOggi:
                case Vendita.EnumStatoVendita.PreventivoScaduto:
                    panelinoPreventivo.Visible = true;
                    panelModalitaIncasso.Visible = true;
                    break;
                case Vendita.EnumStatoVendita.ParzialmentePagato:
                    panelinoPreventivo.Visible = false;
                    panelModalitaIncasso.Visible = true;
                    break;
                case Vendita.EnumStatoVendita.TotalmentePagato:
                    panelinoPreventivo.Visible = false;
                    panelModalitaIncasso.Visible = false;
                    break;
                case Vendita.EnumStatoVendita.NonDefinito:
                    panelinoPreventivo.Visible = false;
                    panelModalitaIncasso.Visible = false;
                    break;
                default:
                    panelinoPreventivo.Visible = false;
                    panelModalitaIncasso.Visible = false;
                    break;
            }
            
            
            // DECIDO IL COLORE DEI VARI BOTTONI A SECONDA DELL'OPZIONE SPECIFICATA
            btnAnticipo.BackColor = btnPreventivo.BackColor = btnSaldo.BackColor = SystemColors.Control;

            switch (TipoIncasso.ToLower())
            {
                case "saldo": 
                    numIncasso.Value = VenditaInAtto.TotaleDaPagare; 
                    btnSaldo.BackColor = Color.Green;
                    numIncasso.ReadOnly = true;
                    break;
                case "caparra":
                    if (numIncasso.Value == 0)
                    { 
                        numIncasso.Value = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetImportoCaparra(VenditaInAtto.ID);
                    }
                    numIncasso.ReadOnly = false;
                    btnAnticipo.BackColor = Color.Green; 
                    break;
                //case "anticipo": 
                //    btnAnticipo.BackColor = Color.Green; 
                //    break;
                default:
                    btnPreventivo.BackColor = Color.Green; 
                    break;
            }
        }

        private bool OverBooking()
        {
            #region controllo overbooking
            foreach (DettaglioVendita dettaglio in VenditaInAtto.DettagliIsProdotto)
            {
                if (Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.GeneraOverBooking(dettaglio, VenditaInAtto))
                {
                    return true;
                }
            }
            #endregion
            return false;
        }
        
        public void ElaboraTariffa()
        {
            if (VenditaInAtto == null) return;

            if (VenditaInAtto.ID != 0)
            {
                if (VenditaInAtto.Dettagli.Count != 0)
                {
                    foreach (DettaglioVendita item in VenditaInAtto.Dettagli)
                    {
                        if (item.InsegnaPosto2 == null || item.InsegnaPosto2 == "")
                            { item.InsegnaPosto2 = item.InsegnaPosto; }
                        item.Operatore = Program.OperatoreAttivo;
                        Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(item);
                    }
                    Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.RicalcolaImportiVendita(VenditaInAtto.ID);
                    VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);
                    SaveDebitoInChiusuraPratica = VenditaInAtto.TotaleDaPagare;
                }
            }

            dataRepeater1.DataSource = VenditaInAtto.DataSourceDettagli;
            dataRepeaterIncassi.DataSource = VenditaInAtto.Incassi;
            importiVendita1.Vendita = VenditaInAtto;

            LayoutFinestra();

        }

        #region bottoni che comandano l'importo all'incasso
        private void BtnAnticipoClick(object sender, EventArgs e)
        {
            TipoIncasso = "caparra";
            LayoutFinestra();
        }

        private void BtnSaldoClick(object sender, EventArgs e)
        {
            TipoIncasso = "saldo";
            
            LayoutFinestra();
        }
        private void BtnPreventivoClick(object sender, EventArgs e)
        {
            TipoIncasso = "preventivo";
            ModalitaIncasso = "Contanti";

            if (!VerificaNominativo())
            {
                infoNominativo1.FindNominativo();
                return; 
            }
            
            SalvaVenditaInAtto();

            List<Incasso> lista = new List<Incasso>();
            lista.Add(new Incasso()
            {
                Buono = new Buono(),
                PuntoVendita=Program.PuntoVenditaSelezionato,
                Settore = Program.SettoreAttivo,
                Vendita = VenditaInAtto,
                Data = DateTime.Today.Date,
                Importo = 0,
                Operatore = Program.OperatoreAttivo,
                ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Single(x => x.Descrizione.ToLower() == ModalitaIncasso.ToLower()),
                TipoIncasso = Program.ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower() == TipoIncasso.ToLower()),
                TipoOperazione = TipoOperazione
            });
            FrmSelectedIncassi(null, new ModalitaIncassoDenaro.IncassiSelezionatiEventArgs() { ListaIncassi = lista });
        }
        #endregion

        #region procedura di registrazione della vendita e degli eventuali incassi


        private void btnIncassoAltri_Click(object sender, EventArgs e)
        {
            decimal importo = numIncasso.Value;

            if (importo == 0)
            {
                if (MessageBox.Show("Importo a ZERO.\nContinuo con l'incasso?", "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question)== DialogResult.No)
                {
                    return;
                }
                //MessageBox.Show("Impossibile procedere, impostato importo a ZERO.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                //return;
            }
            if (!VerificaNominativo())
            {
                infoNominativo1.FindNominativo();
                return; 
            }
            SetDalAl();
            if (VenditaInAtto.Dettagli.Count == 0) return;

            if (!VenditaInAtto.SequenzaOccupazioneRispettata)
            {
                MessageBox.Show("Attenzione, la sequenza delle date non è rispettata", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (OverBooking())
            {
                MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            #region Controllo Validità dei dati inseriti
            //AVVISI PER L'INCASSO DEGLI IMPORTI
            #endregion

            if (infoNominativo1.NominativoCliente == null)
                infoNominativo1.NominativoCliente = new Nominativo() { ID = 0 };

            // SE L'INCASSO E' != 0 ALLORA LA REGISTRAZIONE DELLA VENDITA E' DELEGATA
            // ALLA PROCEDURA D'INCASSO, ALTRIMENTI LA FACCIO SUBITO IN QUANTO NON SI INCASSA NULLA
            // E NON POTREBBE ENTRARE IN PROCEDURA

            SalvaVenditaInAtto();



            ModalitaIncassoDenaro frm = new ModalitaIncassoDenaro
            {
                Distinta = new ModalitaIncassoDenaro.DistintaSingoloIncasso() { TotaleDaIncassare = importo },
                VenditaInAtto = VenditaInAtto,
                TipoOperazione = TipoOperazione,
                TipoIncasso = TipoIncasso,
                ModalitaPagamento = ModalitaIncasso
            };
            frm.SelectedIncassi += FrmSelectedIncassi;
            frm.ShowDialog();
        }

        /// <summary>
        /// REGISTRAZIONE NEL DATABASE DELLA VENDITA
        /// </summary>
        /// <returns></returns>
        void SalvaVenditaInAtto()
        {
            #region registrazione della vendita

            SetDalAl();

            VenditaInAtto.DataScadenzaPreventivo = dtaOpzione.Value.Date;
            VenditaInAtto.NominativoCliente = infoNominativo1.NominativoCliente;
            if (ConvenzioneDaImpostare == null)
            {
                // CLIENTE PRIVATO
                if (VenditaInAtto.ConvenzioneOperatoreTuristico.ID==0)
                    VenditaInAtto.ConvenzioneOperatoreTuristico = new Convenzione() { ID = 1 }; 


            }
            else
            { 
                VenditaInAtto.ConvenzioneOperatoreTuristico = ConvenzioneDaImpostare; 
            }
            
            VenditaInAtto.IDListino = Program.ListinoInUso.ID;
            VenditaInAtto.Annotazioni = txtNote.Text;
            VenditaInAtto.Provvisoria = false;
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto);

            #endregion

            #region registro il buono se utilizzato
            //if (cboBuoni.SelectedIndex != 0)
            //{
            //    Incasso incasso = new Incasso();
            //    //Buono b = cboBuoni.SelectedItem as Buono;
            //    b.DataUtilizzo = DateTime.Now;
            //    b.Utilizzato = true;
            //    Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(b);
            //    incasso.Data = DateTime.Today.Date;
            //    incasso.Buono = b;
            //    incasso.DataRegistrazione = DateTime.Now;
            //    incasso.Importo = b.Importo;
            //    incasso.Operatore = Program.OperatoreAttivo;
            //    incasso.TipoIncasso = incassoSaldo ? Program.tiSaldo : Program.tiAcconto;
            //    incasso.ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Single(x => x.ID == 5);
            //    incasso.Vendita = VenditaInAtto;
            //    Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
            //    VenditaInAtto.Incassi.Add(incasso);
            //}
            #endregion

            LayoutFinestra();
        }

        void FrmSelectedIncassi(object sender, ModalitaIncassoDenaro.IncassiSelezionatiEventArgs e)
        {


            SalvaVenditaInAtto();
            
            #region registrazione dell'incasso della vendita
            // ORA REGISTRO L'INCASSO DELLA VENDITA
            // REGISTRO UNA VOCE D'INCASSO PER IL BUONO ED UNA PER IL DENARO INCASSATO
            VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);

            foreach (Incasso incasso in e.ListaIncassi)
            {
                incasso.DebitoInAperturaPratica = SaveDebitoInAperturaPratica;
                incasso.DebitoInChiusuraPratica = VenditaInAtto.TotaleDaPagare;

                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
                
                VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);
                SaveDebitoInAperturaPratica = VenditaInAtto.TotaleDaPagare; // lasciare così, mi raccomando
            }

            //
            // collegamento degli incassi in lista con i dettagli ancora orfani di pagamento
            // 
            if (TipoIncasso == "saldo")
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.CollegaIncassiADettagli(e.ListaIncassi, VenditaInAtto);
            }
            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
            List<DettaglioVendita> dettagli = new List<DettaglioVendita>();
            foreach (DettaglioVendita item in VenditaInAtto.Dettagli)
            {
                dettagli.Add(item);
            }
            // VUOL DIRE CHE COMPRO QUALCOSA'ALTRO
            if (TipoIncasso == "saldo" && Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetNumeroSaldi(VenditaInAtto.ID) > 1)
            {
                dettagli.RemoveAll(x => VenditaOriginale.Dettagli.Contains(x));
            }
            Stampa.StampaBolletta.Stampa(VenditaInAtto, TipoIncasso, e.ListaIncassi.Sum(x=> x.Importo), dettagli);

            // QUI E' DOVE SI VA A CHIEDERE DELLA PRENOTAZIONE PER L'ANNO PROSSIMO
            // SE L'INCASSO CHE STA IN STAMPA E' UN SALDO DI UNA PRENOTAZIONE DI PIù DI 5 GIORNI, ALLORA CHIEDI PER L'ANNO PROSSIMO
            // VEDIAMO DI METTERE IN PARAMETRO SU TABELLA LA RICHIESTA E IL NUMERO DEI GIORNI
            if (TipoIncasso == "saldo" && Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetNumeroSaldi(VenditaInAtto.ID)==1)
            {
                if (Program.configFile.RichiediPrenotazioneAnnoSuccessivo)
                {
                    if (Program.configFile.NumeroGiorniPerRichiestaAnnoSuccessivo <= VenditaInAtto.GGTotaliProdotto)
                    {
                        // CONFERMARE DUPLICAZIONE DELLE DATE
                        foreach (DettaglioVendita dettaglio in VenditaInAtto.DettagliIsProdotto)
                        {
                            if (OverBooking())
                            {
                                MessageBox.Show("Nel controllo per la proposta per il prossimo anno, \nil sistema ha rilevato un overbooking, \nrisolvi a mano la situazione, grazie.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                        if (MessageBox.Show("Vuoi duplicare questa vendita nell'anno successivo ?", "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.No)
                        {
                            VenditaEffettuata?.Invoke(this, new VenditaEventArgs() { Vendita = VenditaInAtto, ByPassControlloEsistenza=true });
                            chiudiPure = true;
                            Close();
                            return; 
                        }

                        int nuovavendita = Program.ClassePerOccupazione.DuplicaVenditaSuAnnoSuccessivo(VenditaInAtto.ID);

                        Vendita v = Program.ClassePerOccupazione.GetSingolaVendita(nuovavendita);
                        Stampa.StampaBolletta.Stampa(v, "preventivo", 0, v.Dettagli);

                        OpenVendita?.Invoke(this, new VenditaEventArgs() { Vendita = v });

                    }
                }
            }
            #endregion

            // rilascio evento
            VenditaEffettuata?.Invoke(this, new VenditaEventArgs() { Vendita = VenditaInAtto });


            if (TipoOperazione != "storno") { chiudiPure = true; Close(); }

            if (TipoOperazione.ToLower() == "storno")
            {
                TipoIncasso = SaveTipoIncasso;
                TipoOperazione = SaveTipoOperazione;
                ModalitaIncasso = SaveModalitaIncasso;
            }
            LayoutFinestra();

            AzzeraVoucher?.Invoke(this, null);

        }

        #endregion

        private void EditVendita_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (VenditaInAtto.Provvisoria)
            {
                if (!chiudiPure)
                {
                    MessageBox.Show("Usare la funzione di annullamento della vendita.", "Dr-Beach", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    e.Cancel = true;
                }
            }
            else
            {
                if (VerificaNominativo())
                { 
                    SalvaVenditaInAtto();
                    VenditaEffettuata?.Invoke(this, new VenditaEventArgs() { Vendita = null });
                }
                else
                {
                    infoNominativo1.FindNominativo();
                    e.Cancel = true;
                }
            }
            primaAssegnazione = true;
        }

        private void DataRepeater1DrawItem(object sender, Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventArgs e)
        {
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).Dettaglio = VenditaInAtto.DataSourceDettagli[e.DataRepeaterItem.ItemIndex];
            
            if (!(e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).GiaSottoscritto)
            {
                (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).DettaglioModificato += EditVendita_DettaglioModificato;
                (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).CampoModificato += EditVendita_CampoModificato;
                (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).DeleteDettaglio += EditVendita_DeleteDettaglio;
                (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).SplitDettaglio += EditVendita_SplitDettaglio;
                (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).TracciaDettaglio += EditVendita_TracciaDettaglio;
                (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).GiaSottoscritto = true;
            }

        }

        private void EditVendita_TracciaDettaglio(object sender, InfoDettaglioOccupazioneMin.DettaglioEventArgs e)
        {
            if (!e.NuovoDettaglio.IsProdotto) return;

            InsertTracciabilita frm = new InsertTracciabilita()
            {
                IDDettaglio = e.NuovoDettaglio.ID
            };
            frm.Owner = this;
            frm.Show();
        }

        private void EditVendita_SplitDettaglio(object sender, InfoDettaglioOccupazioneMin.DettaglioEventArgs e)
        {
            if (!e.NuovoDettaglio.IsProdotto) return;

            SplitInProgress = e.NuovoDettaglio;


            DettaglioVendita dv = new DettaglioVendita()
            {
                Settore = e.NuovoDettaglio.Settore,
                Vendita = VenditaInAtto,
                Dal = SplitInProgress.Dal,
                Al = SplitInProgress.Al,
                Pacchetto = e.NuovoDettaglio.Pacchetto,
                Operatore = Program.OperatoreAttivo,
                InsegnaPosto = e.NuovoDettaglio.InsegnaPosto,
                InsegnaPosto2 = e.NuovoDettaglio.InsegnaPosto2,
            };
            RichiestaServizio frm = new RichiestaServizio { VenditaDaIncludere = VenditaInAtto };
            frm.DettaglioInAtto = dv;
            frm.DettaglioSelezionato += Frm_DettaglioSplit;
            frm.Owner = this;
            frm.Show();
        }

        private void Frm_DettaglioSplit(object sender, DettaglioEventArgs e)
        {
            if (e.Dettaglio.Dal < SplitInProgress.Dal)
            {
                MessageBox.Show("Data incompatibile, rifare l'operazione con date diverse.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (e.Dettaglio.Al > SplitInProgress.Al)
            {
                MessageBox.Show("Data incompatibile, rifare l'operazione con date diverse.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (e.Dettaglio.Dal == SplitInProgress.Dal && e.Dettaglio.Al == SplitInProgress.Al)
            {
                MessageBox.Show("Questo non è uno split, rifare l'operazione con date diverse.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return; 
            }

            decimal importoOriginale = SplitInProgress.ImportoLordo;
            decimal giorni = Convert.ToDecimal(SplitInProgress.Al.Subtract(SplitInProgress.Dal).TotalDays + 1);

            //  SITUAZIONE IN CUI DIVENTANO DUE PEZZI E NON TRE
            if (e.Dettaglio.Dal == SplitInProgress.Dal || e.Dettaglio.Al == SplitInProgress.Al)
            {
                if (e.Dettaglio.Dal == SplitInProgress.Dal)
                {
                    SplitInProgress.Dal = e.Dettaglio.Al.AddDays(1);
                    SplitInProgress.ImportoLocked = false;
                    SplitInProgress.ImportoScontoLocked = false;
                    if (e.Dettaglio.Pacchetto.Sigla.ToLower() == "resell") /// correzione dell'importo se resell
                    {
                        SplitInProgress.ImportoLocked = true;
                        SplitInProgress.ImportoScontoLocked = true;
                        SplitInProgress.ImportoLordo = importoOriginale; // ultime disposizioni di Stefania del 21/04/2021 / giorni * (decimal)(SplitInProgress.Al.Subtract(SplitInProgress.Dal).TotalDays + 1);

                        e.Dettaglio.ImportoLocked = true;
                        e.Dettaglio.ImportoScontoLocked = true;
                        e.Dettaglio.ImportoLordo = 0;// ultime disposizione di Stefania sel 21/04/2021 -- importoOriginale / giorni * (decimal)(e.Dettaglio.Al.Subtract(e.Dettaglio.Dal).TotalDays + 1);
                    }

                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(e.Dettaglio);
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(SplitInProgress);

                    
                    VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);
                }
                if (e.Dettaglio.Al == SplitInProgress.Al)
                {
                    SplitInProgress.Al = e.Dettaglio.Dal.AddDays(-1);
                    SplitInProgress.ImportoLocked = false;
                    SplitInProgress.ImportoScontoLocked = false;

                    if (e.Dettaglio.Pacchetto.Sigla.ToLower() == "resell") /// correzione dell'importo se resell
                    {
                        SplitInProgress.ImportoLocked = true;
                        SplitInProgress.ImportoScontoLocked = true;
                        SplitInProgress.ImportoLordo = importoOriginale / giorni * (decimal)(SplitInProgress.Al.Subtract(SplitInProgress.Dal).TotalDays + 1);

                        e.Dettaglio.ImportoLocked = true;
                        e.Dettaglio.ImportoScontoLocked = true;
                        e.Dettaglio.ImportoLordo = 0; // ultime disposizioni Stefania del 21/04/2021 -- importoOriginale / giorni * (decimal)(e.Dettaglio.Al.Subtract(e.Dettaglio.Dal).TotalDays + 1);
                    }
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(e.Dettaglio);
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(SplitInProgress);
                    VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);
                }
            }
            else
            {
                DettaglioVendita dva = SplitInProgress.CloneToClass<DettaglioVendita>();
                DettaglioVendita dvb = SplitInProgress.CloneToClass<DettaglioVendita>();
                dva.ID = 0;dvb.ID = 0;
                dva.ImportoLocked = false;
                dva.ImportoScontoLocked = false;
                dvb.ImportoLocked = false;
                dvb.ImportoScontoLocked = false;

                dva.Al = e.Dettaglio.Dal.AddDays(-1);
                dvb.Dal = e.Dettaglio.Al.AddDays(1);

                if (e.Dettaglio.Pacchetto.Sigla.ToLower() == "resell") /// correzione dell'importo se resell
                {
                    dva.ImportoLocked = true;
                    dva.ImportoScontoLocked = true;
                    dva.ImportoLordo = importoOriginale / (giorni - Convert.ToDecimal(e.Dettaglio.Al.Subtract(e.Dettaglio.Dal).TotalDays + 1)) * (decimal)(dva.Al.Subtract(dva.Dal).TotalDays + 1);

                    dvb.ImportoLocked = true;
                    dvb.ImportoScontoLocked = true;
                    dvb.ImportoLordo = importoOriginale / (giorni - Convert.ToDecimal(e.Dettaglio.Al.Subtract(e.Dettaglio.Dal).TotalDays + 1)) * (decimal)(dvb.Al.Subtract(dvb.Dal).TotalDays + 1);

                    e.Dettaglio.ImportoLocked = true;
                    e.Dettaglio.ImportoScontoLocked = true;
                    e.Dettaglio.ImportoLordo = 0; // ultime disposizioni di Stefania del 21/04/2021 importoOriginale / giorni * (decimal)(e.Dettaglio.Al.Subtract(e.Dettaglio.Dal).TotalDays + 1);
                }



                Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(e.Dettaglio);
                Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(dva);
                Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(dvb);
                Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(SplitInProgress);
                VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);
            }


            /// IMPOSTO IL PREZZO DA RICALCOLARE
            /// NON E' UNA COSA DEFINITIVA, SERVE PER SUPERARE PROBLEMI FINCHE' NON SI IMPOSTA UN CONCETTO DI CHAIN TRA I DETTAGLI DELLO STESSO OMBRELLONE
            /// 

            //foreach (DettaglioVendita item in VenditaInAtto.Dettagli)
            //{
            //    item.ImportoLocked = false;
            //    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(item);
            //}


            /// elaborazione del resell
            /// se era un resell allora riprendo il dettagli vendita con le date come da dettaglio passato
            /// 
            if (e.Dettaglio.Pacchetto.Sigla.ToLower() == "resell")
            {
                var a = 1;
            }

            ElaboraTariffa();



            if (OverBooking())
            {
                MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        }
        private void EditVendita_DeleteDettaglio(object sender, InfoDettaglioOccupazioneMin.DettaglioEventArgs e)
        {
            List<Incasso> lista = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetIncassoDettaglioVendita(e.NuovoDettaglio.ID);
            if (lista.Count > 0)
            {
                if (MessageBox.Show("Questo servizio è già stato incassato\nProcedo con lo storno della cifra corrispondente?", "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    StornaServizio(e.NuovoDettaglio);
                    VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);
                }
            }
            else
            {
                VenditaInAtto.Dettagli.Remove(e.NuovoDettaglio);
                Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(e.NuovoDettaglio);
            }
            ElaboraTariffa();
        }


        private void EditVendita_CampoModificato(object sender, InfoDettaglioOccupazioneMin.CampoModificatoEventArgs e)
        {
            DettaglioVendita dv = VenditaInAtto.Dettagli.Find(x => x.ID == e.VecchioDettaglio.ID);
            if (dv != null)
            {
                switch (e.CampoModificato)
                {
                    case InfoDettaglioOccupazioneMin.ListaCampiModificati.ImportoLordo:

                        if (!Program.OperatoreAttivo.CanChangePrice) return;

                        if (e.NuovoDettaglio.ImportoLordo != -1)
                        {
                            dv.ImportoLordo = e.NuovoDettaglio.ImportoLordo;
                            dv.ImportoLocked = true;
                        }
                        else
                        {
                            dv.ImportoLordo = 0;
                            dv.ImportoLocked = false;
                        }
                        break;
                    case InfoDettaglioOccupazioneMin.ListaCampiModificati.PercentualeSconto:
                        if (!Program.OperatoreAttivo.CanMakeDiscounts) return;

                        dv.PercSconto = e.NuovoDettaglio.PercSconto;
                        dv.ImportoScontoLocked = false;
                        break;
                    case InfoDettaglioOccupazioneMin.ListaCampiModificati.ImportoSconto:
                        if (!Program.OperatoreAttivo.CanMakeDiscounts) return;

                        if (e.NuovoDettaglio.ImportoSconto != -1)
                        {
                            dv.ImportoSconto = e.NuovoDettaglio.ImportoSconto;
                            dv.ImportoScontoLocked = true;
                        }
                        else
                        {
                            dv.ImportoSconto = 0;
                            dv.ImportoScontoLocked = false;
                        }
                        break;
                    case InfoDettaglioOccupazioneMin.ListaCampiModificati.DataDal:
                        break;
                    case InfoDettaglioOccupazioneMin.ListaCampiModificati.DataAl:
                        break;
                    case InfoDettaglioOccupazioneMin.ListaCampiModificati.Posto:
                        break;
                    default:
                        break;
                }
                ElaboraTariffa();
            }
        }

        private void EditVendita_DettaglioModificato(object sender, InfoDettaglioOccupazioneMin.DettaglioEventArgs e)
        {
            DettaglioVendita dPrecedente = e.VecchioDettaglio.CloneToClass<DettaglioVendita>();



            DettaglioVendita dv = VenditaInAtto.Dettagli.Find(x => x.ID == e.NuovoDettaglio.ID);
            if (dv != null)
            {
                e.NuovoDettaglio.ID = dv.ID;
                e.NuovoDettaglio.ImportoLordo = 0;
                e.NuovoDettaglio.ImportoLocked = false;
                e.NuovoDettaglio.ImportoSconto = 0;
                e.NuovoDettaglio.ImportoScontoLocked = false;
                ElaboraTariffa();
                // ORA VERIFICO CHE L'IMPORTO DEL VECCHIO RISPETTO AL NUOVO
                DettaglioVendita dvRenew = VenditaInAtto.Dettagli.Find(x => x.ID == e.NuovoDettaglio.ID);
                if (dvRenew != null)
                {
                    if (dPrecedente.ImportoNetto != dvRenew.ImportoNetto)
                    {
                        if (MessageBox.Show(string.Format("Gli importi della riga sono cambiati: {0} invece di {1}, volete mantenere l'importo precedente?",dvRenew.ImportoNetto.ToString(), dPrecedente.ImportoNetto.ToString()), "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question)== DialogResult.Yes)
                        {
                            dvRenew.ImportoLordo = dPrecedente.ImportoNetto;
                            dvRenew.ImportoLocked = true;
                            dvRenew.ImportoSconto = 0;
                            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(dvRenew);
                            ElaboraTariffa();
                        }
                    }
                }

            }
        }

        private void btnIncassoCnt_Click(object sender, EventArgs e)
        {
            decimal importo = 0;

            importo = numIncasso.Value;

            if (importo == 0 && Program.VoucherImpostato == "")
            {
                if (MessageBox.Show("Importo a ZERO.\nContinuo con l'incasso?", "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
                //MessageBox.Show("Impossibile procedere, impostato importo a ZERO.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                //return;
            }

            if (!VerificaNominativo())
            {
                infoNominativo1.FindNominativo();
                return; 
            }


            ModalitaIncasso = "contanti";
            



            SetDalAl();

            if (VenditaInAtto.Dettagli.Count == 0) return;


            if (!VenditaInAtto.SequenzaOccupazioneRispettata)
            {
                MessageBox.Show("Attenzione, la sequenza delle date non è rispettata", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (OverBooking())
            {
                MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // VenditaInAtto.Dettagli.ForEach(x => x.Vendita = VenditaInAtto);

            #region Controllo Validità dei dati inseriti
            //AVVISI PER L'INCASSO DEGLI IMPORTI
            if (importo == 0 && Program.VoucherImpostato=="")
            {
                if (MessageBox.Show("Procedere senza incassare nulla?\nQuesto produrrà una prenotazione.", "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.No)
                    return;
            }

            #endregion

            if (infoNominativo1.NominativoCliente == null)
            {
                // se vanno testati i giorni

                infoNominativo1.NominativoCliente = new Nominativo() { ID = 0 };
            }
            
            List<Incasso> lista = new List<Incasso>();
            lista.Add(new Incasso()
            {
                Buono = new Buono(),
                PuntoVendita = Program.PuntoVenditaSelezionato,
                Settore = Program.SettoreAttivo,
                Vendita = VenditaInAtto,
                Data = DateTime.Today.Date,
                Importo = importo,
                Operatore = Program.OperatoreAttivo,
                ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Find(x => x.Descrizione.ToLower()==ModalitaIncasso.ToLower()),
                TipoIncasso = Program.ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower()==TipoIncasso.ToLower()),
                TipoOperazione = TipoOperazione
            });
            if (Program.VoucherImpostato != "")
            {
                Voucher v = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetInfoVoucher(Program.VoucherImpostato);
                lista.Add(new Incasso()
                {
                    Buono = new Buono(),
                    PuntoVendita = Program.PuntoVenditaSelezionato,
                    Settore = Program.SettoreAttivo,
                    Vendita = VenditaInAtto,
                    Voucher = v,
                    Data = DateTime.Today.Date,
                    Importo = 0,
                    Operatore = Program.OperatoreAttivo,
                    ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Find(x => x.Descrizione.ToLower() == "voucher"),
                    TipoIncasso = Program.ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower() == TipoIncasso.ToLower()),
                    TipoOperazione = TipoOperazione
                });
            }
            numIncasso.Value = importo;

            FrmSelectedIncassi(null, new ModalitaIncassoDenaro.IncassiSelezionatiEventArgs() { ListaIncassi = lista });

        }

        private void dataRepeater1_Validating(object sender, CancelEventArgs e)
        {
        }

        private void AddExtraAccessorio(Vendita v, string siglaPacchetto, string siglaPosizione)
        {
            SetDalAl();

            Dal = DateTime.Today;

            Pacchetto p = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == siglaPacchetto);
            if (p == null) return;

            DettaglioVendita dettaglioPadre = null;
            if (dataRepeater1.CurrentItem != null)
            {
                dettaglioPadre = (dataRepeater1.CurrentItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).Dettaglio;
                Dal = dettaglioPadre.Dal;
                Al = dettaglioPadre.Al;
            }


            /// VERIFICA DELL'AGGANCIO DELL'ACCESSORIO AD UN PRODOTTO
            if (p.IsAccessorio)
            {
                // PROVIAMO UN TEST DI QUESTO GENERE
                if (dettaglioPadre==null)
                {
                    MessageBox.Show("Un accessorio va agganciato ad un prodotto.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return; 
                }
                if (!dettaglioPadre.IsProdotto)
                {
                    MessageBox.Show("Un accessorio va agganciato ad un prodotto.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            DateTime mDal;
            DateTime mAl;

            if (p.RichiediPeriodo)
            {
                Program.InputData.MinDate = Dal;
                Program.InputData.MaxDate = Al;
                Program.InputData.Title = "Extra - Accessorio";
                Program.InputData.Message = "Inserire la data INIZIALE di fruizione del servizio (" + siglaPacchetto + ").";
                Program.InputData.DefaultDate = Dal;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                mDal = Program.InputData.SelectedDate.Value;

                Program.InputData.MinDate = Dal;
                Program.InputData.MaxDate = Al;
                Program.InputData.Title = "Extra - Accessorio";
                Program.InputData.Message = "Inserire la data FINALE di fruizione del servizio (" + siglaPacchetto + ").";
                Program.InputData.DefaultDate = Al;
                Program.InputData.ShowDialog();
                if (!Program.InputData.SelectedDate.HasValue) return;
                mAl = Program.InputData.SelectedDate.Value;
            }
            else
            {
                mDal = mAl = Dal;
            }


            DettaglioVendita dv = new DettaglioVendita();
            
            dv.Dal = mDal;
            dv.Al = mAl;
            dv.Pacchetto = p;
            dv.Posizione = Program.ProxyProgramma.Posizioni.Find(x => x.Sigla.ToLower() == siglaPosizione);
            dv.Vendita = v;
            dv.Settore = Program.SettoreAttivo;
            dv.InsegnaPosto = "";
            dv.InsegnaPosto2 = "";

            if (p.IsAccessorio)
            {
                if (dettaglioPadre != null)
                { 
                    dv.IDPadre = dettaglioPadre.ID;
                    dv.Settore = dettaglioPadre.Settore;
                }
            }


            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(dv);
            v.Dettagli.Add(dv);
            ElaboraTariffa();
        }

        #region AddExtraAccessori

        private void BtnLClick(object sender, EventArgs e)
        {
            if (VenditaInAtto.DettagliIsProdotto.Count==0)
                AddExtraAccessorio(VenditaInAtto, "sl", "s");
            else
                AddExtraAccessorio(VenditaInAtto, "l", "s");
        }

        private void BtnSClick(object sender, EventArgs e)
        {
            if (VenditaInAtto.DettagliIsProdotto.Count == 0)
                AddExtraAccessorio(VenditaInAtto, "ssd", "s");
            else
                AddExtraAccessorio(VenditaInAtto, "s", "s");
        }

        private void btnCAS001_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas001", "s");
        }

        private void btnCAS007_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas007", "s");
        }

        private void BtnCAS014_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas014", "s");
        }

        private void BtnCAS030_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas030", "s");
        }

        private void BtnCAS056_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas056", "s");
        }

        private void btnCAS142_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas142", "s");
        }

        private void btnBraccialetto_Click(object sender, EventArgs e)
        {
        }

        private void btnTSH_Click(object sender, EventArgs e)
        {
        }

        private void btnTSK_Click(object sender, EventArgs e)
        {
        }

        private void btnTSA_Click(object sender, EventArgs e)
        {
        }

        private void btnRD02_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRD1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRD2_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRD5_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRD10_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRD56_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRD142_Click(object sender, EventArgs e)
        {
            
        }

        private void btnLR_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "lr", "s");
        }

        private void btnLVIP_Click(object sender, EventArgs e)
        {

        }

        #endregion

        #region AddProdotto
        public void AddProdottoCompleto(Vendita vendita, Posto p, DateTime dal, DateTime al)
        {
            DettaglioVendita d = new DettaglioVendita()
            {
                Vendita = vendita,
                Dal = dal,
                Al = al,
                Settore = p.Settore,
                Pacchetto = p.PacchettoPredefinito,
                Posizione = p.Posizione,
                InsegnaPosto = p.Insegna,
                InsegnaPosto2 = p.Insegna2,
                Riga = p.Riga,
                Colonna = p.Colonna,
                ImportoLordo = 0,
                ImportoLocked = false,
                ImportoSconto = 0,
                ImportoScontoLocked = false,
                PercSconto = 0,
                Operatore= Program.OperatoreAttivo
            };
            vendita.Dettagli.Add(d);
            ElaboraTariffa();
            VenditaEffettuata?.Invoke(this, new VenditaEventArgs() { Vendita = VenditaInAtto });

        }

        private void AddProdotto(Vendita vendita)
        {
            Pacchetto p = new Pacchetto();

            if (VenditaInAtto.DettagliIsProdotto.Count == 0)
            {
                if (DateTime.Now >= Program.configFile.InizioStagione)
                {
                    Dal = DateTime.Now.Date;
                }
                else
                {
                    Dal = Program.configFile.InizioStagione;
                }
                Al = Program.configFile.FineStagione;
            }
            else
            {
                Dal = VenditaInAtto.DettagliIsProdotto.First().Dal;
                Al = VenditaInAtto.DettagliIsProdotto.First().Al;
                p = VenditaInAtto.DettagliIsProdotto.First().Pacchetto;
            }

            //frm.MinDate = Dal;
            //frm.MaxDate = Al;
            RichiestaServizio frm = new RichiestaServizio();
            frm.VenditaDaIncludere = vendita;
            DettaglioVendita dv = new DettaglioVendita()
            {
                Settore = Program.SettoreAttivo,
                Vendita = vendita,
                Dal = Dal,
                Al = Al,
                Pacchetto = p
            };
            frm.DettaglioInAtto = dv;
            frm.DettaglioSelezionato += frm_DettaglioSelezionata;
            frm.Owner = this;
            frm.Show();

        }
        void frm_DettaglioSelezionata(object sender, DettaglioEventArgs e)
        {
            e.Dettaglio.Vendita = VenditaInAtto;

            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(e.Dettaglio);
            VenditaInAtto.Dettagli.Add(e.Dettaglio);

            ElaboraTariffa();

            if (OverBooking())
            {
                MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            AddProdotto(VenditaInAtto);
        }
        #endregion

        private void dataRepeaterIncassi_DrawItem(object sender, Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventArgs e)
        {
            (e.DataRepeaterItem.Controls["infoIncasso"] as InfoIncasso).Incasso = VenditaInAtto.Incassi[e.DataRepeaterItem.ItemIndex];

            if (!(e.DataRepeaterItem.Controls["infoIncasso"] as InfoIncasso).GiaSottoscritto)
            {
                (e.DataRepeaterItem.Controls["infoIncasso"] as InfoIncasso).EditRequest += EditVendita_EditRequest;
                (e.DataRepeaterItem.Controls["infoIncasso"] as InfoIncasso).GiaSottoscritto = true;
            }

        }

        private void EditVendita_EditRequest(object sender, InfoIncasso.IncassoEventArgs e)
        {
            EditIncasso frm = new EditIncasso();
            frm.Incasso = e.Incasso;
            frm.Owner = this;
            frm.Edit += Frm_Edit;
            frm.Show();
            
        }
        private void Frm_Edit(object sender, EditIncasso.EditEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(e.Incasso);
            VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);
        }
        void StornaIncasso(Incasso incasso)
        {
            List<DettaglioVendita> dettagli = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetDettagliVenditaIncasso(incasso.ID);
            foreach (DettaglioVendita dettaglio in dettagli)
            {
                if (MessageBox.Show(string.Format("{0} - Dal {1} al {2} € {3} è associato all'incasso,\nLo elimino?"
                    , dettaglio.InsegnaPosto2
                    , dettaglio.Dal.ToShortDateString()
                    , dettaglio.Al.ToShortDateString()
                    , dettaglio.ImportoNetto.ToString("n2")), "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(dettaglio);
                }
            }

            // PER LO STORNO DELL'INCASSO, PROVVEDO A REGISTRARE UN MOVIMENTO UGUALE E CONTRARIO
            Incasso storno = new Incasso();
            storno = incasso.Clone();


            SaveTipoIncasso = TipoIncasso;
            SaveTipoOperazione = TipoOperazione;
            SaveModalitaIncasso = ModalitaIncasso;

            TipoOperazione = "storno";
            TipoIncasso = storno.TipoIncasso.Descrizione.ToLower();
            ModalitaIncasso = storno.ModalitaIncasso.Descrizione.ToLower();

            storno.Importo *= -1;
            storno.ID = 0;
            storno.Operatore = Program.OperatoreAttivo;
            storno.TipoOperazione = TipoOperazione;
            storno.PuntoVendita = Program.PuntoVenditaSelezionato;
            storno.Settore = Program.SettoreAttivo;

            List<Incasso> lista = new List<Incasso>();
            lista.Add(storno);
            FrmSelectedIncassi(null, new ModalitaIncassoDenaro.IncassiSelezionatiEventArgs() { ListaIncassi = lista });
        }
        void StornaServizio(DettaglioVendita dettaglio)
        {
            List<Incasso> incassi = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetIncassoDettaglioVendita(dettaglio.ID);
            decimal importoStorno = dettaglio.ImportoNetto;

            if (incassi.Count > 0)
            {
                if (MessageBox.Show(string.Format("{0} - Dal {1} al {2} € {3} è associato all'incasso,\nLo elimino?"
                    , dettaglio.InsegnaPosto2
                    , dettaglio.Dal.ToShortDateString()
                    , dettaglio.Al.ToShortDateString()
                    , dettaglio.ImportoNetto.ToString("n2")), "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(dettaglio);

                    Incasso storno = new Incasso();
                    storno = incassi[0].CloneToClass<Incasso>();


                    SaveTipoIncasso = TipoIncasso;
                    SaveTipoOperazione = TipoOperazione;
                    SaveModalitaIncasso = ModalitaIncasso;

                    TipoOperazione = "storno";
                    TipoIncasso = storno.TipoIncasso.Descrizione.ToLower();
                    ModalitaIncasso = storno.ModalitaIncasso.Descrizione.ToLower();

                    storno.Importo = -1 * importoStorno;
                    storno.ID = 0;
                    storno.Operatore = Program.OperatoreAttivo;
                    storno.TipoOperazione = TipoOperazione;
                    storno.PuntoVendita = Program.PuntoVenditaSelezionato;
                    storno.Settore = Program.SettoreAttivo;

                    List<Incasso> lista = new List<Incasso>
                    {
                        storno
                    };
                    FrmSelectedIncassi(null, new ModalitaIncassoDenaro.IncassiSelezionatiEventArgs() { ListaIncassi = lista });
                }
            }

            // PER LO STORNO DELL'INCASSO, PROVVEDO A REGISTRARE UN MOVIMENTO UGUALE E CONTRARIO
        }
        private void esciToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Close();
        }
        private void stornoIncassoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Incasso incasso;
            incasso = (dataRepeaterIncassi.CurrentItem.Controls["infoIncasso"] as InfoIncasso).Incasso;


            if (incasso.Importo > 0)
            {
                if (MessageBox.Show(string.Format("Confermi lo storno di {0}\nincassati in data {1}\ndall'operatore {2} ?", incasso.Importo.ToString("n2"), incasso.Data.ToShortDateString(), incasso.Operatore.Nominativo), "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return;
                else


                    StornaIncasso(incasso);
            }

        }
        private void ripristinaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confermi il ripristino ?\nLe modifiche apportate da quando\nhai aperto la scheda saranno annullate !", "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            
            if (VenditaInAtto.Dettagli.Count > 0)
            {
                Program.ClassePerOccupazione.EliminaDettagliDaVendita(VenditaInAtto);
            }
            VenditaInAtto.Annotazioni = VenditaOriginale.Annotazioni;
            VenditaInAtto.NominativoCliente = VenditaOriginale.NominativoCliente;
            VenditaInAtto.DataScadenzaPreventivo = VenditaOriginale.DataScadenzaPreventivo;
            SalvaVenditaInAtto();
            foreach (DettaglioVendita item in VenditaOriginale.Dettagli)
            {
                item.ID = 0;
                VenditaInAtto.Dettagli.Add(item);
            }
            ElaboraTariffa();


        }
        private void ristampaBollettaToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog commonDialog = new OpenFileDialog
            {
                Multiselect=false,
                CheckFileExists = true,
                CheckPathExists = true,
                Filter = "Bollette Pdf|*" + VenditaInAtto.ID.ToString() + "*.pdf",
                InitialDirectory = ParametriGlobali.PathPdfs
            };
            commonDialog.ShowDialog();

            if (commonDialog.FileName == "") return;


            GemBox.Document.ComponentInfo.SetLicense("DEFR-0NDE-HT7P-JZE5");
            var document = GemBox.Document.DocumentModel.Load(commonDialog.FileName);

            try
            {
                document.Print(Program.configFile.StampanteBolletta);
            }
            catch (Exception ex)
            {
                LogErrore.Salva(ex, "EditVendita: stampa su '" + Program.configFile.StampanteBolletta + "' fallita, fallback su stampante default");
                try
                {
                    document.Print();
                }
                catch (Exception ex2)
                {
                    LogErrore.Salva(ex2, "EditVendita: anche fallback stampante default fallito");
                    MessageBox.Show("Non sono riuscito a stampare, verifica le stampanti !");
                }
            }
        }
        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Close();
        }
        private void annullamentoPaticaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        void AnnullamentoVendita()
        {
            if (MessageBox.Show("Confermi l'annullamento della pratica ?\nDopo questa operazione non sarà possibile fare nient'altro, solo richiedere info da ricerca specifica.", "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            Program.ClassePerOccupazione.StornaVendita(VenditaInAtto, Program.OperatoreAttivo);

            LayoutFinestra();

            VenditaEffettuata?.Invoke(this, new VenditaEventArgs() { Vendita = VenditaInAtto });

            if (VenditaInAtto.TotaleIncassi != 0)
            {
                Stampa.StampaBolletta.Stampa(VenditaInAtto, "annullamento", 0, VenditaInAtto.Dettagli);
            }

            chiudiPure = true;
            Close();

        }
        void ChiusuraVendita()
        {
            if (MessageBox.Show("Confermi la chiusura della pratica e liberare l'occupazione da oggi fino alla fine della vendita ?\nDopo questa operazione non sarà possibile fare nient'altro, solo richiedere info da ricerca specifica.", "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;



            DateTime dataChiusura = DateTime.Today;

            Program.InputData.MinDate = VenditaInAtto.Dal;
            Program.InputData.MaxDate = VenditaInAtto.Al;
            Program.InputData.Title = "DR - Beach";
            Program.InputData.Message = "Inserire la data di chiusura della vendita.";
            Program.InputData.DefaultDate = Dal<=DateTime.Today.Date? DateTime.Today.Date:Dal;
            Program.InputData.ShowDialog();
            if (!Program.InputData.SelectedDate.HasValue) return;

            dataChiusura = Program.InputData.SelectedDate.Value;

            Program.ClassePerOccupazione.ChiudiVendita(VenditaInAtto, Program.OperatoreAttivo, dataChiusura);

            VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);

            LayoutFinestra();

            VenditaEffettuata?.Invoke(this, new VenditaEventArgs() { Vendita = VenditaInAtto });

            Stampa.StampaBolletta.Stampa(VenditaInAtto, "chiusura", 0, VenditaInAtto.Dettagli);
            chiudiPure = true;
            Close();

        }
        private void annullaVenditaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnnullamentoVendita();
        }
        private void chiusuraVenditaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChiusuraVendita();
        }
        private bool VerificaNominativo()
        {
            if (TipoIncasso == "saldo")
            {
                if (VenditaInAtto.NominativoCliente.ID == 0)
                {
                    VenditaInAtto.NominativoCliente = infoNominativo1.NominativoGenerico;
                    return true;
                }
            }
            if (TipoIncasso == "caparra" || TipoIncasso == "preventivo")
            {
                if (VenditaInAtto.NominativoCliente.ID == 0)
                {
                    MessageBox.Show("Non c'è nominativo collegato alla vendita.\nE' obbligatorio sciegliere un nome.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }
            }

            return true;
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            TipoIncasso = "ristampa";
            Stampa.StampaBolletta.Stampa(VenditaInAtto, TipoIncasso, 0, VenditaInAtto.Dettagli);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void infoDettaglio_Load_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "1h", "s");
        }

        private void infoNominativo1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void registraResellToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // INSERISCE UN IMPORTO DI CREDITO IN RESELL
            decimal importo = 0;
            string strInput = Microsoft.VisualBasic.Interaction.InputBox("Inserire importo a credito.", "Inserimento importo resell", importo.ToString("0.00"));
            if (strInput == "") return;
            try
            {
                importo = Convert.ToDecimal(strInput);
            }
            catch (Exception)
            {
                importo = 0;
            }
            if (importo == 0) return;

            ModalitaIncasso = "resell";
            TipoIncasso = "saldo";

            List<Incasso> lista = new List<Incasso>();
            lista.Add(new Incasso()
            {
                Buono = new Buono(),
                PuntoVendita = Program.PuntoVenditaSelezionato,
                Settore = Program.SettoreAttivo,
                Vendita = VenditaInAtto,
                Data = DateTime.Today.Date,
                Importo = importo,
                Operatore = Program.OperatoreAttivo,
                ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Find(x => x.Descrizione.ToLower() == ModalitaIncasso.ToLower()),
                TipoIncasso = Program.ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower() == TipoIncasso.ToLower()),
                TipoOperazione = TipoOperazione
            });

            numIncasso.Value = importo;

            FrmSelectedIncassi(null, new ModalitaIncassoDenaro.IncassiSelezionatiEventArgs() { ListaIncassi = lista });


        }

        private void cboRicaricaDoccia_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboRicaricaDoccia.SelectedIndex == -1) return;
            if (cboRicaricaDoccia.SelectedIndex == 0) return;

            string codice = ((Pacchetto)cboRicaricaDoccia.SelectedItem).Sigla;


            AddExtraAccessorio(VenditaInAtto, codice.ToLower(), "s");
            cboRicaricaDoccia.SelectedIndex = 0;
        }

        private void cboFashion_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboFashion.SelectedIndex == -1) return;
            if (cboFashion.SelectedIndex == 0) return;

            string codice = ((Pacchetto)cboFashion.SelectedItem).Sigla;

            AddExtraAccessorio(VenditaInAtto, codice.ToLower(), "s");
            cboFashion.SelectedIndex = 0;
        }

        private void cboFashion_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
