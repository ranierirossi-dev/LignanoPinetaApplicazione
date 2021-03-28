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

namespace Cassa.FormsProgramma.LsgModifiche
{
    public partial class VenditaNormale : Form
    {
        public Convenzione ConvenzioneDaImpostare { get; set; }
        
        bool incassoSaldo = true;
        private string tipoIncasso = "saldo";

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
                if (mVendita == null) return;
                if (mVendita.DataSourceDettagli == null) return;
                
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

        public VenditaNormale()
        {
            InitializeComponent();
            InizializzaFinestra();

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

            //var buoni = Program.ProxyProgramma.Buoni.Where(x => !x.Utilizzato).OrderBy(x => x.Codice).ToList();
            //buoni.Insert(0, new Buono() { ID = 0, Codice = "- NO -" });
            //cboBuoni.DataSource = buoni;

        }

        private void VenditaNormale_Load(object sender, EventArgs e)
        {
            if (DateTime.Today.Date < Program.configFile.InizioStagione)
            { BtnPreventivoClick(null, null); }
            else
            { BtnSaldoClick(null, null); }

                #region registrazione della vendita

                Vendita nuovaVendita = new Vendita();
            nuovaVendita.Provvisoria = true;
            nuovaVendita.Anno = Dal.Year;
            nuovaVendita.ProgressivoAnno = 0;
            nuovaVendita.TipoVoce = new TipoVoceDettaglioContratto() { ID = 1 };// posto ombrellone (o cabina)
            nuovaVendita.Dal = Dal;
            nuovaVendita.Al = Al;
            nuovaVendita.DataScadenzaPreventivo = dtaOpzione.Value.Date;
            nuovaVendita.PuntoVendita = Program.PuntoVenditaSelezionato;
            nuovaVendita.OperatoreCassa = Program.OperatoreAttivo;
            nuovaVendita.NominativoCliente = new Repository.Anagrafiche.Nominativo() { ID = 0 };
            
            if (ConvenzioneDaImpostare == null)
                nuovaVendita.ConvenzioneOperatoreTuristico = new Convenzione() { ID = 1 };// CLIENTE PRIVATO
            else
                nuovaVendita.ConvenzioneOperatoreTuristico = ConvenzioneDaImpostare;


            nuovaVendita.CanalediVendita = new CanaleDiVendita() { ID = 1 };// VENDITA ALLA CASSA

            nuovaVendita.IDListino = Program.ListinoInUso.ID;
            nuovaVendita.TariffaRilevata = 0;

            nuovaVendita.Sconto = 0;
            nuovaVendita.Annotazioni = "";
            VenditaInAtto = nuovaVendita;
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto);

            lblID.Text = "ID: " + VenditaInAtto.ID.ToString();
            lblOperatore.Text = VenditaInAtto.OperatoreCassa.Nominativo;
            if (PostoIndicato.PacchettoPredefinito.ID != 0)
            {
                AggiungiPacchettoAiDettagli(Program.ProxyProgramma.Pacchetti.Find(x => x.Equals(PostoIndicato.PacchettoPredefinito)));
            }
            #endregion
        }


        private void LayoutFinestra()
        {
            btnAnticipo.BackColor = btnPreventivo.BackColor = btnSaldo.BackColor = SystemColors.Control;

            switch (tipoIncasso.ToLower())
            {
                case "opzione":
                    btnPreventivo.BackColor = Color.LightGreen;
                    btnIncasso.Text = "Salva";
                    lblOpzione.Visible = true;
                    dtaOpzione.Visible = true;
                    numIncasso.Visible = false;
                    break;
                case "caparra":
                    btnAnticipo.BackColor = Color.LightGreen;
                    btnIncasso.Text = "INCASSO CONTANTI";
                    lblOpzione.Visible = false;
                    dtaOpzione.Visible = false;
                    numIncasso.Visible = true;
                    break;
                case "saldo":
                    btnSaldo.BackColor = Color.LightGreen;
                    btnIncasso.Text = "INCASSO CONTANTI";
                    lblOpzione.Visible = false;
                    dtaOpzione.Visible = false;
                    numIncasso.Visible = true;
                    break;
                default:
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
        
        
        public void ElaboraTariffa(object sender, EventArgs events)
        {

            lblTariffa.Text = "0";
            lblSconto.Text = "0";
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
            TariffaBase = VenditaInAtto.Dettagli.Sum(x=> x.ImportoLordo);

            lblTariffa.Text = TariffaBase.ToString("n2");
            lblSconto.Text = Sconto.ToString("n2");

            dataRepeater1.DataSource = VenditaInAtto.DataSourceDettagli;
            // QUESTO CONTROLLO SERVE PER BYPASS DELLE PRENOTAZIONI DELLE CONVENZIONI CHE VANNO DAL 1/1 AL 31/12
            if (VenditaInAtto.Dal.Day == 1 && VenditaInAtto.Dal.Month == 1 & VenditaInAtto.Al.Day == 31 && VenditaInAtto.Al.Month == 12)
            {
                incassoSaldo = false;
                TariffaCalcolata = 0;
                numIncasso.Value = TariffaCalcolata;
                return;
            }
            // calcolo degli eventuali sconti
            decimal importoDopoSconto1=0;
            importoDopoSconto1 = TariffaBase - Sconto;

            TariffaCalcolata = importoDopoSconto1;

            incassoSaldo = true;
            numIncasso.Value = TariffaCalcolata;

        }

        private void CboScontiSelectedIndexChanged(object sender, EventArgs e)
        {
            ElaboraTariffa(sender, EventArgs.Empty);
        }

        #region bottoni che comandano l'importo all'incasso
        private void BtnAnticipoClick(object sender, EventArgs e)
        {
            tipoIncasso = "caparra";
            incassoSaldo = false;
            numIncasso.Value = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetImportoCaparra(VenditaInAtto.ID);
            LayoutFinestra();
        }

        private void BtnSaldoClick(object sender, EventArgs e)
        {
            tipoIncasso = "saldo";
            incassoSaldo = true;
            numIncasso.Value = TariffaCalcolata;
            LayoutFinestra();
        }
        private void BtnPreventivoClick(object sender, EventArgs e)
        {
            tipoIncasso = "opzione";
            incassoSaldo = false;
            numIncasso.Value = 0;
            LayoutFinestra();
        }
        #endregion

        #region procedura di registrazione della vendita e degli eventuali incassi


        private void BtnConfermaClick(object sender, EventArgs e)
        {
            SetDalAl();

            if (!VenditaInAtto.SequenzaOccupazioneRispettata)
            {
                MessageBox.Show("Attenzione, la sequenza delle date non è rispettata", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            
            if (VenditaInAtto.Dettagli.Count == 0) return;

            if (OverBooking())
            {
                MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            VenditaInAtto.Dettagli.ForEach(x => x.Vendita = VenditaInAtto);

            #region Controllo Validità dei dati inseriti
            //AVVISI PER L'INCASSO DEGLI IMPORTI
            if (numIncasso.Value == 0)
            {
                if (MessageBox.Show("Procedere senza incassare nulla?\nQuesto produrrà una prenotazione.", "Vendita", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.No)
                    return;
            }

            //if (numIncasso.Value != 0 && numIncasso.Value != TariffaCalcolata)
            //{
            //    if (MessageBox.Show("Procedere con incasso parziale?", "Vendita", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
            //        return;
            //}
            #endregion

            if (infoNominativo1.NominativoCliente == null)
                infoNominativo1.NominativoCliente = new Nominativo() { ID = 0 };


            // SE L'INCASSO E' != 0 ALLORA LA REGISTRAZIONE DELLA VENDITA E' DELEGATA
            // ALLA PROCEDURA D'INCASSO, ALTRIMENTI LA FACCIO SUBITO IN QUANTO NON SI INCASSA NULLA
            // E NON POTREBBE ENTRARE IN PROCEDURA
            if (numIncasso.Value == 0)
            {
                SalvataggioVenditaConDettagli();

                Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "prenotazione", tipoIncasso, 0, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                Stampa.StampaBolletta.Stampa(VenditaInAtto, "prenotazione", 0, VenditaInAtto.Dettagli, VenditaInAtto.TariffaRilevata,0,0,0);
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
            #region registrazione della vendita

            SetDalAl();

            VenditaInAtto.DataScadenzaPreventivo = dtaOpzione.Value.Date;

            VenditaInAtto.NominativoCliente = infoNominativo1.NominativoCliente;

            if (ConvenzioneDaImpostare == null)
                VenditaInAtto.ConvenzioneOperatoreTuristico = new Convenzione() { ID = 1 };// CLIENTE PRIVATO
            else
                VenditaInAtto.ConvenzioneOperatoreTuristico = ConvenzioneDaImpostare;

            VenditaInAtto.IDListino = Program.ListinoInUso.ID;
            VenditaInAtto.TariffaRilevata = TariffaBase;

            if (cboSconti.SelectedItem == null) 
                VenditaInAtto.PercSconto = 0;
            else
                VenditaInAtto.PercSconto = (int)((KeyValuePair<string, decimal>)cboSconti.SelectedItem).Value;


            VenditaInAtto.Sconto = Sconto;
            VenditaInAtto.Annotazioni = txtNote.Text;
            VenditaInAtto.Provvisoria = false;

            foreach (DettaglioVendita item in VenditaInAtto.DettagliIsAccessorio)
            {
                item.InsegnaPosto2 = item.InsegnaPosto;
            }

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
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto.Dettagli);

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
                incasso.TipoIncasso = incassoSaldo ? Program.tiSaldo : Program.tiAcconto;
                incasso.TipoOperazione = tipoIncasso;
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
                VenditaInAtto.Incassi.Add(incasso);
            }
            VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(VenditaInAtto.ID);


            if (!incassoSaldo)
            {
                Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "prenotazione", tipoIncasso, numIncasso.Value, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                Stampa.StampaBolletta.Stampa(VenditaInAtto, "prenotazione", numIncasso.Value, VenditaInAtto.Dettagli,VenditaInAtto.TariffaRilevata,numIncasso.Value,0,0);
            }
            else
            {
                if (VenditaInAtto.Al.Subtract(VenditaInAtto.Dal).Days==0)
                {
                    Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "giornaliero", tipoIncasso, numIncasso.Value, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                    Stampa.StampaBolletta.Stampa(VenditaInAtto, "giornaliero", numIncasso.Value, VenditaInAtto.Dettagli, VenditaInAtto.TariffaRilevata, 0, Sconto, numIncasso.Value);
                }
                else
                {
                    Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "abbonamento", tipoIncasso, numIncasso.Value, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                    Stampa.StampaBolletta.Stampa(VenditaInAtto, "abbonamento", numIncasso.Value, VenditaInAtto.Dettagli, VenditaInAtto.TariffaRilevata, 0, Sconto, numIncasso.Value);
                }
            }

            #endregion
            // rilascio evento
            if (VenditaEffettuata != null)
                VenditaEffettuata(this, new VenditaEventArgs() { Vendita = VenditaInAtto });

            Close();
        }

        #endregion

        private void VenditaStandard_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (VenditaInAtto.Provvisoria)
            {
                if (MessageBox.Show("State abbandonando la vendita\nContinuare ?", "Vendita", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
                else
                {
                    Program.ClassePerOccupazione.DelOpzione(VenditaInAtto.ID);

                    if (VenditaEffettuata != null)
                        VenditaEffettuata(this, new VenditaEventArgs() { Vendita = null });
                }
            }

        }

        private void DataRepeater1DrawItem(object sender, Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventArgs e)
        {
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).Dettaglio = VenditaInAtto.DataSourceDettagli[e.DataRepeaterItem.ItemIndex];
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).DettaglioModificato += VenditaNormale_DettaglioModificato;
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazioneMin).CampoModificato += VenditaNormale_ImportoModificato;
        }

        private void VenditaNormale_ImportoModificato(object sender, InfoDettaglioOccupazioneMin.CampoModificatoEventArgs e)
        {
            DettaglioVendita dv = VenditaInAtto.Dettagli.Find(x => x.ID == e.VecchioDettaglio.ID);
            if (dv != null)
            {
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
                ElaboraTariffa(null, null);
            }
        }

        private void VenditaNormale_DettaglioModificato(object sender, InfoDettaglioOccupazioneMin.DettaglioEventArgs e)
        {
            DettaglioVendita dv = VenditaInAtto.Dettagli.Find(x => x.ID == e.Dettaglio.ID);
            if (dv != null)
            {
                VenditaInAtto.Dettagli.Remove(dv);
                e.Dettaglio.ImportoLordo = 0;
                VenditaInAtto.Dettagli.Add(e.Dettaglio);
                ElaboraTariffa(null, null);
            }

        }

        private void BtnEliminaServizioClick(object sender, EventArgs e)
        {
            try
            {
                if (VenditaInAtto.DataSourceDettagli.Count != 0)
                {
                    DettaglioVendita de = VenditaInAtto.DataSourceDettagli.Last();
                    VenditaInAtto.Dettagli.Remove(de);
                    Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(de);
                    ElaboraTariffa(null, EventArgs.Empty);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Impossibile eliminare servizi", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AggiungiPacchettoAiDettagli(Pacchetto pac)
        {
            DettaglioVendita d = new DettaglioVendita()
            {
                Vendita = VenditaInAtto,
                Dal = Dal,
                Al = Al,
                Settore = PostoIndicato.Settore,
                Pacchetto = pac,
                Posizione = PostoIndicato.Posizione,
                InsegnaPosto = PostoIndicato.Insegna,
                InsegnaPosto2 = PostoIndicato.Insegna2,
                Riga = PostoIndicato.Riga,
                Colonna = PostoIndicato.Colonna
            };

            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(VenditaInAtto.Dettagli);
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(d);
            VenditaInAtto.Dettagli.Clear();
            VenditaInAtto.Dettagli.Add(d);

            ElaboraTariffa(this, EventArgs.Empty);
            if (OverBooking())
            {
                MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SetDalAl();

            if (VenditaInAtto.Dettagli.Count == 0) return;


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

            VenditaInAtto.Dettagli.ForEach(x => x.Vendita = VenditaInAtto);

            #region Controllo Validità dei dati inseriti
            //AVVISI PER L'INCASSO DEGLI IMPORTI
            if (numIncasso.Value == 0)
            {
                if (MessageBox.Show("Procedere senza incassare nulla?\nQuesto produrrà una prenotazione.", "Vendita", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.No)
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
                Vendita = new Vendita(),
                Data = DateTime.Today.Date,
                Importo = numIncasso.Value,
                Operatore = new Repository.Anagrafiche.Operatore(),
                ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Single(x => x.ID == 1),
                TipoIncasso = Program.ProxyProgramma.TipoIncasso.Single(x => x.ID == 1)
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

        private void button1_Click(object sender, EventArgs e)
        {
            AddExtraAccessorio(VenditaInAtto, "rb", "s");
        }
        #endregion

        #region AddProdotto
        private void AddProdotto(Vendita vendita, string SiglaPacchetto)
        {
            RichiestaServizio frm = new RichiestaServizio();

            if (DateTime.Now >= Program.configFile.InizioStagione)
            {
                Dal = DateTime.Now.Date;
            }
            else
            {
                Dal = Program.configFile.InizioStagione;
            }
            Al = Program.configFile.FineStagione;

            frm.MinDate = Dal;
            frm.MaxDate = Al;
            frm.VenditaDaIncludere = vendita;
            DettaglioVendita dv = new DettaglioVendita()
            {
                Settore = Program.SettoreAttivo,
                Vendita = vendita,
                Dal = Dal,
                Al = Al,
                Pacchetto = Program.ProxyProgramma.Pacchetti.Find(x=> x.Sigla.ToLower()==SiglaPacchetto.ToLower())
            };
            frm.DettaglioInAtto = dv;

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

        private void btnProdotto_Click(object sender, EventArgs e)
        {
            AddProdotto(VenditaInAtto, "light");
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            AddProdotto(VenditaInAtto, "light");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AddProdotto(VenditaInAtto, "elite");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AddProdotto(VenditaInAtto, "vip");
        }


        #endregion

        private void dataRepeater1_CurrentItemIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataRepeater1_DeletingItems(object sender, Microsoft.VisualBasic.PowerPacks.DataRepeaterAddRemoveItemsCancelEventArgs e)
        {
            DettaglioVendita dv = VenditaInAtto.DataSourceDettagli[e.ItemIndex];

            VenditaInAtto.Dettagli.Remove(dv);
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(dv);

            ElaboraTariffa(null, null);
            
        }
    }
}
