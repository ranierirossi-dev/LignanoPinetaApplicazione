using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Repository.Anagrafiche;
using Repository.Listini;
using Repository.Occupazione;
using Repository.Pacchetti;
using Repository.Mappa;
using Repository.Incassi;
using Cassa.FormsProgramma.Lsg;
using Repository.ManagerArchivi;
using System.IO;

namespace Cassa.FormsProgramma.LsgModifiche
{
    public partial class EditVendita : Form
    {
        #region Variabili della Form

        bool primaAssegnazione = true;
        
        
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
            get
            {
                return mVendita;
            }
            set
            {
                mVendita = value;

                if (primaAssegnazione)
                {
                    SaveDebitoInAperturaPratica = mVendita.TotaleDaPagare;
                    SaveDebitoInChiusuraPratica = SaveDebitoInAperturaPratica;
                    primaAssegnazione = false;
                }


                if (mVendita == null) return;
                if (mVendita.DataSourceDettagli == null) return;

                dataRepeater1.DataSource = VenditaInAtto.DataSourceDettagli;
                dataRepeaterIncassi.DataSource = VenditaInAtto.Incassi;
                importiVendita1.Vendita = VenditaInAtto;
                infoNominativo1.NominativoCliente = value.NominativoCliente;
                txtNote.Text = value.Annotazioni;
                dtaOpzione.Value = value.DataScadenzaPreventivo;
            }
        }

        public Vendita VenditaOriginale { get; set; }

        #endregion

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

            try
            {
                VenditaOriginale = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);
            }

            catch (Exception)
            {

            }
            LayoutFinestra();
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
            if (VenditaInAtto == null) return;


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
            toolTip.SetToolTip(btnLVIP, "Lettino Vip.");

            toolTip.SetToolTip(btnL, "Lettino supplementare all'ombrellone.");
            toolTip.SetToolTip(btnS, "Sdraio supplementare all'ombrellone.");

            toolTip.SetToolTip(btnCAS001, "Cassaforte supplementare all'ombrellone.");
            toolTip.SetToolTip(btnCAS007, "Cassaforte supplementare all'ombrellone.");
            toolTip.SetToolTip(btnCAS014, "Cassaforte supplementare all'ombrellone.");
            toolTip.SetToolTip(btnCAS030, "Cassaforte supplementare all'ombrellone.");
            toolTip.SetToolTip(btnCAS056, "Cassaforte supplementare all'ombrellone.");
            toolTip.SetToolTip(btnCAS142, "Cassaforte supplementare all'ombrellone.");

            toolTip.SetToolTip(btnRD02, "Extra da inserire alla vendita corrente.");
            toolTip.SetToolTip(btnRD1, "Extra da inserire alla vendita corrente.");
            toolTip.SetToolTip(btnRD10, "Extra da inserire alla vendita corrente.");
            toolTip.SetToolTip(btnRD142, "Extra da inserire alla vendita corrente.");
            toolTip.SetToolTip(btnRD2, "Extra da inserire alla vendita corrente.");
            toolTip.SetToolTip(btnRD5, "Extra da inserire alla vendita corrente.");
            toolTip.SetToolTip(btnRD56, "Extra da inserire alla vendita corrente.");

            toolTip.SetToolTip(btnBraccialetto, "Extra da inserire alla vendita corrente.");
            toolTip.SetToolTip(btnTSA, "Extra da inserire alla vendita corrente.");
            toolTip.SetToolTip(btnTSH, "Extra da inserire alla vendita corrente.");
            toolTip.SetToolTip(btnTSK, "Extra da inserire alla vendita corrente.");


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
                    break;
                case "caparra":
                    numIncasso.Value = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetImportoCaparra(VenditaInAtto.ID);
                    btnAnticipo.BackColor = Color.Green; 
                    break;
                case "anticipo": 
                    btnAnticipo.BackColor = Color.Green; 
                    break;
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
            TipoIncasso = "Preventivo";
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
            if (numIncasso.Value == 0)
            {
                MessageBox.Show("Impossibile procedere, impostato importo a ZERO.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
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

            ModalitaIncassoDenaro frm = new ModalitaIncassoDenaro();
            frm.Distinta = new ModalitaIncassoDenaro.DistintaSingoloIncasso() { TotaleDaIncassare = numIncasso.Value };
            frm.VenditaInAtto = VenditaInAtto;
            frm.TipoOperazione = TipoOperazione;
            frm.TipoIncasso = TipoIncasso;
            frm.ModalitaPagamento = ModalitaIncasso;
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
            Stampa.StampaBolletta.Stampa(VenditaInAtto, TipoIncasso, numIncasso.Value, VenditaInAtto.Dettagli);

            // QUI E' DOVE SI VA A CHIEDERE DELLA PRENOTAZIONE PER L'ANNO PROSSIMO
            // SE L'INCASSO CHE STA IN STAMPA E' UN SALDO DI UNA PRENOTAZIONE DI PIù DI 5 GIORNI, ALLORA CHIEDI PER L'ANNO PROSSIMO
            // VEDIAMO DI METTERE IN PARAMETRO SU TABELLA LA RICHIESTA E IL NUMERO DEI GIORNI
            if (TipoIncasso == "saldo")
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
                            return;

                        int nuovavendita = Program.ClassePerOccupazione.DuplicaVenditaSuAnnoSuccessivo(VenditaInAtto.ID);
                        Vendita v = Program.ClassePerOccupazione.GetSingolaVendita(nuovavendita);
                        Stampa.StampaBolletta.Stampa(v, "preventivo", 0, v.Dettagli);

                    }
                }
            }
            #endregion

            // rilascio evento
            VenditaEffettuata?.Invoke(this, new VenditaEventArgs() { Vendita = VenditaInAtto });

            Close();

            //if (TipoOperazione.ToLower() == "storno")
            //{
            //    TipoIncasso = SaveTipoIncasso;
            //    TipoOperazione = SaveTipoOperazione;
            //    ModalitaIncasso = SaveModalitaIncasso;
            //}
            //LayoutFinestra();
        }

        #endregion

        private void EditVendita_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (VenditaInAtto.Provvisoria)
            {
                if (MessageBox.Show("State abbandonando la vendita\nContinuare ?", "DR - Beach", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
                else
                {
                    Program.ClassePerOccupazione.DelOpzione(VenditaInAtto.ID);
                    MessageBox.Show("Vendita annullata !", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    VenditaEffettuata?.Invoke(this, new VenditaEventArgs() { Vendita = null });
                }
            }
            else
            {
                if (VerificaNominativo())
                    if (VenditaInAtto.NominativoCliente.ID == 0)
                    {
                        Program.ClassePerOccupazione.DelOpzione(VenditaInAtto.ID);
                        MessageBox.Show("Vendita annullata !", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        VenditaEffettuata?.Invoke(this, new VenditaEventArgs() { Vendita = null });
                    }
                    else
                    {
                        SalvaVenditaInAtto();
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
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).DettaglioModificato += EditVendita_DettaglioModificato;
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).CampoModificato += EditVendita_CampoModificato;
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).DeleteDettaglio += EditVendita_DeleteDettaglio;
        }

        private void EditVendita_DeleteDettaglio(object sender, InfoDettaglioOccupazioneMin.DettaglioEventArgs e)
        {
            VenditaInAtto.Dettagli.Remove(e.Dettaglio);
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(e.Dettaglio);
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
                        dv.PercSconto = e.NuovoDettaglio.PercSconto;
                        dv.ImportoScontoLocked = false;
                        break;
                    case InfoDettaglioOccupazioneMin.ListaCampiModificati.ImportoSconto:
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
            DettaglioVendita dv = VenditaInAtto.Dettagli.Find(x => x.ID == e.Dettaglio.ID);
            if (dv != null)
            {
                VenditaInAtto.Dettagli.Remove(dv);
                e.Dettaglio.ImportoLordo = 0;
                e.Dettaglio.ImportoLocked = false;
                e.Dettaglio.ImportoSconto = 0;
                e.Dettaglio.ImportoScontoLocked = false;

                VenditaInAtto.Dettagli.Add(e.Dettaglio);
                ElaboraTariffa();
            }

        }


        private void btnIncassoCnt_Click(object sender, EventArgs e)
        {



            if (numIncasso.Value == 0)
            {
                MessageBox.Show("Impossibile procedere, impostato importo a ZERO.", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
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
            if (numIncasso.Value == 0)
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
                Importo = numIncasso.Value,
                Operatore = Program.OperatoreAttivo,
                ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Find(x => x.Descrizione.ToLower()==ModalitaIncasso.ToLower()),
                TipoIncasso = Program.ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower()==TipoIncasso.ToLower()),
                TipoOperazione = TipoOperazione
            });
            FrmSelectedIncassi(null, new ModalitaIncassoDenaro.IncassiSelezionatiEventArgs() { ListaIncassi = lista });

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

        private void AddExtraAccessorio(Vendita v, string siglaPacchetto, string siglaPosizione)
        {
            SetDalAl();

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
            AddExtraAccessorio(VenditaInAtto, "l", "s");
        }

        private void BtnSClick(object sender, EventArgs e)
        {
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

        private void btnCAS014_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas014", "s");
        }

        private void btnCAS030_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas030", "s");
        }

        private void btnCAS056_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas056", "s");
        }

        private void btnCAS142_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "cas142", "s");
        }

        private void btnBraccialetto_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "bra", "s");
        }

        private void btnTSH_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "tsh", "s");
        }

        private void btnTSK_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "tsk", "s");
        }

        private void btnTSA_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "tsa", "s");
        }

        private void btnRD02_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd02", "s");
        }

        private void btnRD1_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd1", "s");
        }

        private void btnRD2_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd2", "s");
        }

        private void btnRD5_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd5", "s");
        }

        private void btnRD10_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd10", "s");
        }

        private void btnRD56_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd56", "s");
        }

        private void btnRD142_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rd142", "s");
        }

        private void btnLR_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "lr", "s");
        }

        private void btnLVIP_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "lv", "s");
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

        }

        private void AddProdotto(Vendita vendita)
        {
            RichiestaServizio frm = new RichiestaServizio();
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

        void frm_DettaglioSelezionata(object sender, RichiestaServizio.DettaglioEventArgs e)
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
        }

        void StornaIncasso(Incasso incasso)
        {
            
            // PER LO STORNO DELL'INCASSO, PROVVEDO A REGISTRARE UN MOVIMENTO UGUALE E CONTRARIO
            Incasso storno = new Incasso();
            storno = incasso.Clone();


            SaveTipoIncasso = TipoIncasso;
            SaveTipoOperazione = TipoOperazione;
            SaveModalitaIncasso = ModalitaIncasso;

            TipoOperazione = "Storno";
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
            catch (Exception)
            {
                try
                {
                    document.Print();
                }
                catch (Exception)
                {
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

            Stampa.StampaBolletta.Stampa(VenditaInAtto, "annullamento", 0, VenditaInAtto.Dettagli);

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
            if (VenditaInAtto.GGTotaliProdotto >= 0)
            {
                if (VenditaInAtto.NominativoCliente.ID == 0)
                {
                    if (MessageBox.Show("Non c'è nominativo collegato alla vendita.\nVoi inserirlo adesso ?", "DR - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
