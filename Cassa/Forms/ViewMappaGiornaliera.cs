using System.Drawing;
using System.IO;
using Cassa;
using Cassa.Forms.Lsg;
using Cassa.Forms.Pers;
using Repository.Anagrafiche;
using Repository.Listini;
using Repository.ManagerArchivi;
using Repository.Mappa;
using Repository.Pacchetti;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Proxy;
using Repository.Occupazione;
using System.Data.SqlClient;
using System.Collections;
using GemBox.Document;
using Microsoft.VisualBasic;
using Cassa.Eventi;
using Cassa.Forms.Temp;
using Repository.Incassi;

namespace Cassa.Forms
{
    public partial class ViewMappaGiornaliera : Form
    {
        private float ZoomFactor = 1f;
        //private bool ByPassEsistenzaForm = false;
        public DateTime FineStagione { get; set; }

        private Vendita venditaTmp;

        private Convenzione convenzioneTmp;
        public Convenzione ConvenzioneAttiva 
        {
            get 
            { 
                return convenzioneTmp; 
            }
            set 
            { 
                convenzioneTmp = value;
                if (ConvenzioneAttiva != null)
                {
                    convenzioniToolStripMenuItem.BackColor = ConvenzioneAttiva.Colore;
                } 
                else
                {
                    convenzioniToolStripMenuItem.BackColor = System.Drawing.Color.White;
                }
            }
        }

        public string TipoPrenotazioneConvenzione { get; set; }


        private Point saveOrigine = new Point(0, 0);
        private int saveImpianto = 0;
        private int saveImpiantoFinale = 1000;

        private List<IntervalloGiorni> listaIntervalli;
        private List<Tariffa> listaTariffe;
        private List<Stagionalita> listaStagionalita;
        private List<Periodi> listaPeriodi;

        private DateTime mdataFinePeriodo;
        public DateTime DataFinePeriodo 
        {
            get
            { return mdataFinePeriodo; }
            set
            {
                mdataFinePeriodo = value;
                lblDataFinePeriodo.Text = DataFinePeriodo.ToShortDateString();
                lblGiorni.Text = (DataFinePeriodo.Subtract(dtaDal.Value.Date).Days + 1).ToString();
                //EventoRefreshSettore(this, EventArgs.Empty);
            } 
        }

        private void RegistraPrenotazioneConvenzione(Convenzione c, Posto p, Pacchetto pk, DateTime dal, DateTime al)
        {
            Vendita v = new Vendita();
            v.Provvisoria = false;
            v.Anno = dal.Year;
            v.ProgressivoAnno = 0;
            v.TipoVoce = new TipoVoceDettaglioContratto() { ID = 1 };// posto ombrellone (o cabina)
            v.Dal = dal;
            v.Al = al;
            v.PuntoVendita = Program.PuntoVenditaSelezionato;
            v.OperatoreCassa = Program.OperatoreAttivo;
            v.NominativoCliente = new Nominativo() { ID = 0 };
            v.ConvenzioneOperatoreTuristico = c;
            v.CanalediVendita = new CanaleDiVendita() { ID = 1 };// VENDITA ALLA CASSA
            v.MezzaGiornata = false;
            v.IDListino= Program.ListinoInUso.ID;
            v.TariffaRilevata = 0;
            v.Sconto = 0;
            v.Annotazioni = "";
            v.DataProvvisoria = DateTime.Today;
            v.DataScadenzaPreventivo = DateTime.Today;
            DettaglioVendita d = new DettaglioVendita()
            {
                Vendita = v,
                Dal = dal,
                Al = al,
                Settore = p.Settore,
                Pacchetto = pk,
                Posizione = p.Posizione,
                InsegnaPosto = p.Insegna,
                InsegnaPosto2= p.Insegna2,
                Riga = p.Riga,
                Colonna = p.Colonna
            };
            v.Dettagli.Add(d);
            if (Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.GeneraOverBooking(d))
            {
                DataTable dt = Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.GeneraOverBookingElenco(d);
                string over = "";
                foreach (DataRow row in dt.Rows)
                {
                    try
                    {
                        over += string.Format($"Vendita {row[0]} - {row[1]} -> {row[2]}");
                    }
                    catch (Exception)
                    {
                        
                    }
                }



                MessageBox.Show("Impossibile continuare in quanto si verifica overbooking.\n" + over, "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(v);
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(d);
        }

        public ViewMappaGiornaliera()
        {
            InitializeComponent();
            dtaDal.Value = Program.configFile.InizioStagione;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.ombrellone;
            
            timer1.Enabled = true;
            
            dtaDal.Value = Program.configFile.InizioStagione;
            DataFinePeriodo = Program.configFile.InizioStagione;
            
            CostruzioneSettori(Program.PuntoVenditaSelezionato.Settori);

            cboListino.DisplayMember = "descrizione";
            cboListino.DataSource = Program.ProxyProgramma.Listini;

            listaIntervalli = Program.ProxyProgramma.Intervalli;
            listaStagionalita = Program.ProxyProgramma.Stagionalita;

            listaPeriodi = new List<Periodi>();
            foreach (Stagionalita s in listaStagionalita)
            {
                listaPeriodi.AddRange(s.Periodi);
            }

            dtaDal.ValueChanged += EventoRefreshSettore;

            if (Program.configFile.Listino != "")
            {
                cboListino.Text = Program.configFile.Listino;
            }

            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder(Program.configFile.ConnectionString);
            this.Text = string.Format("Spiaggia - {0}, Database {1}, Listino {2}", Stampa.StampaBolletta.TraduciUfficio(Program.PuntoVenditaSelezionato.Insegna), sb.InitialCatalog, Program.configFile.Listino);


            BtnGiornoClick(null, null);

        }

        private void CboListinoSelectedIndexChanged(object sender, EventArgs e)
        {
            Program.ListinoInUso = cboListino.SelectedItem as Listino;

            listaTariffe = Program.ProxyProgramma.Tariffe.Where(x => x.Listino.ID == (cboListino.SelectedItem as Listino).ID).ToList();
        }

        private void EventoRefreshSettore(object sender, EventArgs e)
        {
            DisegnaSingoloSettore(tabSettori.SelectedTab.Tag as Settore);
        }




        #region Disegno dei Settori
        private void CostruzioneSettori(List<Settore> listaSettori)
        {
            tabSettori.TabPages.Clear();

            tabSettori.SuspendLayout();
            foreach (Settore settore in listaSettori)
            {
                tabSettori.TabPages.Add("settore:" + settore.ID.ToString(), settore.Zona.Descrizione + " - " + settore.Descrizione);
                Panel pannello = new Panel();
                pannello.Name = "pannello:" + settore.ID.ToString();
                tabSettori.TabPages["settore:" + settore.ID.ToString()].Controls.Add(pannello);
                tabSettori.TabPages["settore:" + settore.ID.ToString()].Tag = settore;
                tabSettori.TabPages["settore:" + settore.ID.ToString()].BackColor = System.Drawing.Color.Transparent;
                try
                {
                    tabSettori.TabPages["settore:" + settore.ID.ToString()].BackgroundImage = new Bitmap(Path.Combine(Application.StartupPath, "SfondoSettore.jpg"));
                    tabSettori.TabPages["settore:" + settore.ID.ToString()].BackgroundImageLayout = ImageLayout.Stretch;
                }
                catch (Exception)
                {
                    
                }
                
                pannello.Dock = DockStyle.Fill;
                DisegnaSingoloSettore(settore);

            }
            tabSettori.ResumeLayout();
            tabSettori.Selected += TabSettoriSelected;
            Program.SettoreAttivo = tabSettori.TabPages[0].Tag as Settore;

        }

        void TabSettoriSelected(object sender, TabControlEventArgs e)
        {
            Program.SettoreAttivo = tabSettori.SelectedTab.Tag as Settore;

            DisegnaSingoloSettore(tabSettori.SelectedTab.Tag as Settore);
        }

        private string tipoMappa = "occupazione";
        private void DisegnaSingoloSettore(Settore settore)
        {

            Panel pannello = tabSettori.TabPages["settore:" + settore.ID.ToString()].Controls["pannello:" + settore.ID.ToString()] as Panel;
            pannello.Controls.Clear();

            List<Posto> lposti = Program.ClassePerOccupazione.GetDisponibilita(dtaDal.Value.Date, DataFinePeriodo.Date, settore);
            List<Ospite> lospiti = Program.ClassePerOccupazione.GetListaOspitiSettore(dtaDal.Value.Date, settore.ID);
            List<ElementoGrafico> lgrafica = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetElementiGrafici(settore);
            List<AbbinamentoPostoConvenzione> labbinamenti = Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetAbbinamentiSettore(settore);

            GridPostoImg g = new GridPostoImg();

            g.Name = "picture" + settore.ID.ToString();
            g.BackColor = System.Drawing.Color.Transparent;

            if (tipoMappa == "occupazione")
            {
                g.ListaPosti = lposti;
                g.ListaPosti.ForEach(x =>
                {

                    x.DataInVisualizzazione = dtaDal.Value.Date;


                    SizeF sizeF = new SizeF();
                    sizeF.Width = x.Dimensioni.Width * ZoomFactor;
                    sizeF.Height = x.Dimensioni.Height * ZoomFactor;
                    x.Dimensioni = sizeF;
                    x.Origine = new PointF(x.Origine.X * ZoomFactor, x.Origine.Y * ZoomFactor);

                    Ospite ospite = lospiti.Find(y => y.Riga == x.Riga && y.Colonna == x.Colonna);
                    if (ospite != null)
                    {
                        x.Insegna = $"{x.Insegna}+";
                        x.Insegna2 = $"{x.Insegna2}+";
                    }
                });


                g.ElementiGrafici = lgrafica;
                g.ElementiGrafici.ForEach(x =>
                {
                    SizeF sizeF = new SizeF();
                    sizeF.Width = x.Dimensioni.Width * ZoomFactor;
                    sizeF.Height = x.Dimensioni.Height * ZoomFactor;
                    x.Dimensioni = sizeF;
                    x.Origine = new PointF(x.Origine.X * ZoomFactor, x.Origine.Y * ZoomFactor);
                });

                g.AbbinamentiPostoConvenzione = labbinamenti;
            }
            if (tipoMappa == "presenze")
            {
                g.ListaPosti = lposti;
                g.ElementiGrafici = lgrafica;
                g.AbbinamentiPostoConvenzione = labbinamenti;
            }
            if (tipoMappa == "nomi")
            {
                lposti.ForEach(y =>
                {
                    y.Dimensioni = new SizeF(Convert.ToSingle(100), Convert.ToSingle(50));
                    y.Origine = new PointF(y.Colonna * y.Dimensioni.Width, y.Riga * y.Dimensioni.Height);
                });
                g.ListaPosti = lposti;
                g.AbbinamentiPostoConvenzione = labbinamenti;
            }

            g.OrigineDisegnoPosti = new Point(0, 0);
            g.DataDaVisualizzare = DataFinePeriodo.Date;
            
            g.TipoInformazione = tipoMappa;

            g.DrawListaPosti(saveImpianto, saveImpiantoFinale);
            g.DrawAbbinamenti();

            int wmax = 0;
            int hmax = 0;
            if (lposti.Count > 0)
            {
                wmax = (int)lposti.Max(x => (x.Origine.X + x.Dimensioni.Width)) + 1;
                hmax = (int)lposti.Max(x => (x.Origine.Y + x.Dimensioni.Height)) + 1;
            }
            int wmax1 = 0;
            int hmax1 = 0;
            if (lgrafica.Count > 0)
            {
                wmax1 = (int)lgrafica.Max(x => (x.Origine.X + x.Dimensioni.Width)) + 1;
                hmax1 = (int)lgrafica.Max(x => (x.Origine.Y + x.Dimensioni.Height)) + 1;
            }


            g.Size = new System.Drawing.Size(Math.Max(wmax, wmax1), Math.Max(hmax, hmax1));

            pannello.Controls.Add(g);

            g.MouseClick += GMouseClick;
            g.MouseMove += GMouseMove;
        }

        void GMouseMove(object sender, GridPostoImg.PostoEventArgs e)
        {
            lblPostoX.Text = string.Format("Posto: {0} -  | {1} |  - {2}  ({3},{4}) - {5}", e.Posto.Settore.DescrizioneCompleta, e.Posto.Insegna2,  e.Posto.Insegna, e.Posto.Riga.ToString(), e.Posto.Colonna.ToString(), e.Posto.BagninoPredefinito.Nominativo.ToString());
            lblPostoX.Font = new Font(lblPostoX.Font, lblPostoX.Font.Style | FontStyle.Bold);

            if (e.Posto.VenditaAssegnata.ID != 0)
            {
                if (e.Posto.VenditaAssegnata.Dettagli.Count > 0)
                {
                    string testoNome = "";

                    if (e.Posto.VenditaAssegnata.ConvenzioneOperatoreTuristico.ID != 1)
                    {
                        Convenzione conv = Program.ProxyProgramma.Convenzioni.Find(x => x.ID == e.Posto.VenditaAssegnata.ConvenzioneOperatoreTuristico.ID);
                        if (conv != null)
                        {
                            testoNome = conv.Insegna + " (" + e.Posto.VenditaAssegnata.Annotazioni + ") ";
                        }
                        else
                        {
                            testoNome = "Convenzione non trovata";
                        }
                    }
                    else
                    {
                        testoNome = e.Posto.VenditaAssegnata.NominativoCliente.NominativoCompleto;
                    }
                    lblVenditaX.Text = string.Format("Vendita: " + e.Posto.VenditaAssegnata.ID.ToString() + " " + e.Posto.VenditaAssegnata.DettagliIsProdotto[0].Pacchetto.Sigla + ", {0}, dal {1} al {2} (vale {3} pagati {4})-{5}", testoNome, e.Posto.VenditaAssegnata.Dal.ToShortDateString(), e.Posto.VenditaAssegnata.Al.ToShortDateString(), (e.Posto.VenditaAssegnata.TotaleNetto).ToString("n2"), e.Posto.VenditaAssegnata.Incassi.Sum(x => x.Importo).ToString("n2"), e.Posto.VenditaAssegnata.DataCreazione.ToString());
                }
                else
                    lblVenditaX.Text = "";
            }
            else
            { 
                lblVenditaX.Text = ""; 
            }

            lblDensita.Text = "";


            if (e.MouseEvent.Delta != 0)
            {
                saveOrigine.Offset(0, e.MouseEvent.Delta);
            }
            else
            {

            }
        }

        private void BtnRight_Click(object sender, EventArgs e)
        {
            Settore s = (tabSettori.SelectedTab.Tag as Settore);
            Panel pannello = tabSettori.TabPages["settore:" + s.ID.ToString()].Controls["pannello:" + s.ID.ToString()] as Panel;
            GridPostoImg griglia = pannello.Controls["picture" + s.ID.ToString()] as GridPostoImg;

            if (saveImpianto+15 < s.Colonne)
                saveImpianto += 15;



            DisegnaSingoloSettore(s);

            return;


            //int proxX = griglia.Left - (pannello.ClientSize.Width / 3);

            //if (proxX < (pannello.ClientSize.Width - griglia.Width))
            //    griglia.Left = pannello.ClientSize.Width - griglia.Width;
            //else
            //    griglia.Left = proxX;

            //saveOrigine = griglia.Location;

        }

        private void BtnLeft_Click(object sender, EventArgs e)
        {
            
            Settore s = (tabSettori.SelectedTab.Tag as Settore);
            Panel pannello = tabSettori.TabPages["settore:" + s.ID.ToString()].Controls["pannello:" + s.ID.ToString()] as Panel;
            GridPostoImg griglia = pannello.Controls["picture" + s.ID.ToString()] as GridPostoImg;

            if (saveImpianto-15>=0)
                saveImpianto -= 15;

            DisegnaSingoloSettore(s);
            
            return;

            //int proxX = griglia.Left + (pannello.Width / 3);
            
            
            //griglia.Left = griglia.Left + (pannello.Width / 3);

            //if (proxX > 0)
            //    griglia.Left = 0;
            //else
            //    griglia.Left = proxX;


            //saveOrigine = griglia.Location;

        }

        #endregion

        #region gestione delle operazioni dell'applicazione

        void GMouseClick(object sender, GridPostoImg.PostoEventArgs e)
        {

            // GESTIONE DELL'OSPITE SE CLICCO CON IL TASTO destro PREMUTO
            if (e.MouseEvent.Button == MouseButtons.Right)
            {
                DateTime dataOspite = dtaDal.Value.Date;
                int idsettoreOspite = Program.SettoreAttivo.ID;
                int rigaOspite = e.Posto.Riga;
                int colonnaOspite = e.Posto.Colonna;
                Ospite ospite;
                try
                {
                    ospite = Program.ClassePerOccupazione.GetOspitiPosto(dataOspite, idsettoreOspite, rigaOspite, colonnaOspite)[0];
                    if (ospite==null)
                    {
                        ospite = new Ospite() { ID = 0, Dal = dtaDal.Value.Date, Al = DataFinePeriodo, IDSettore = idsettoreOspite, Riga = rigaOspite, Colonna = colonnaOspite, Descrizione = "" };
                    };
                }
                catch (Exception)
                {
                    ospite = new Ospite() { ID = 0, Dal = dtaDal.Value.Date, Al = DataFinePeriodo, IDSettore = idsettoreOspite, Riga = rigaOspite, Colonna = colonnaOspite, Descrizione = "" };
                    
                }
                FormOspite frm = new FormOspite();
                frm.ospite = ospite;
                frm.ShowDialog();
                DisegnaSingoloSettore(Program.SettoreAttivo);
                return;
            }


            Posto original = e.Posto;
            // verifica preventiva se il posto è stato occupato via internet
            List<Posto> lposti = Program.ClassePerOccupazione.GetDisponibilita(dtaDal.Value.Date, DataFinePeriodo.Date, Program.SettoreAttivo);
            Posto attualizzato = lposti.Find(x=> x.ID == e.Posto.ID);
            if (attualizzato != null)
            {
                e.Posto = attualizzato;
            }

            /// REGOLA DEI POSTI VOUCHER
            /// SE NELLE PRIME 3 FILE, ALLORA METTO TUTTO OCCUPATO
            /// 
            if (Program.VoucherImpostato != "")
            {
                if (e.Posto.Riga > 0 && e.Posto.Riga <= 3)
                {
                    MessageBox.Show("Attenzione, posto non vendibile con un voucher...", "Dr-Beach", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DisegnaSingoloSettore(Program.SettoreAttivo);
                    return;
                }
            }
            /////////////////////////////////////////////////////////////


            if (!original.Occupato && attualizzato.Occupato)
            {
                MessageBox.Show("Attenzione, posto appena venduto da altri..", "Dr-Beach", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DisegnaSingoloSettore(Program.SettoreAttivo);
                return;
            }

            Posto posto = e.Posto;
            if (posto.Occupato)
            {
                if (SchedaVenditaAperta()) return;

                if ((ConvenzioneAttiva == null) || TipoPrenotazioneConvenzione != "stagionale")
                {
                    Vendita v = Program.ClassePerOccupazione.GetSingolaVendita(posto.VenditaAssegnata.ID);
                    /// gestione dei permessi dell'operatore esterno
                    /// 
                    bool puoiProcedere = false;
                    if (Program.OperatoreAttivo.OperatoreEsterno)
                    {
                        if (Program.OperatoreAttivo.Equals(v.OperatoreCassa))
                        {
                            puoiProcedere = true;
                        }
                        else
                        {
                            puoiProcedere = false;
                        }
                    }
                    else
                    {
                        puoiProcedere = true;
                    }

                    if (!puoiProcedere) return;

                    if (!Program.OperatoreAttivo.ModifyAllotment)
                    {
                        if (v.ConvenzioneOperatoreTuristico.ID != Program.ProxyProgramma.Convenzioni.SingleOrDefault(x => x.Insegna.ToLower() == "internet").ID
                            &&
                            v.ConvenzioneOperatoreTuristico.ID != Program.ProxyProgramma.Convenzioni.SingleOrDefault(x => x.ID==1).ID
                        ) return;
                    }
                    
                    
                    
                    if (ParametriGlobali.FinestraRichiestaServizio.ToLower() == "default")
                    {
                        Cassa.Forms.Default.EditVendita formInformazioni = new Cassa.Forms.Default.EditVendita();
                        //EditVendita formInformazioni = new EditVendita();
                        formInformazioni.VenditaInAtto = v;
                        formInformazioni.TipoOperazione = "Edit";
                        formInformazioni.Owner = this;
                        formInformazioni.VenditaEffettuata += FrmVenditaEffettuata;
                        formInformazioni.OpenVendita += Frm_OpenVendita;
                        formInformazioni.Show();
                    }
                    if (ParametriGlobali.FinestraRichiestaServizio.ToLower() == "lp")
                    {
                        Cassa.Forms.Pers.EditVendita formInformazioni = new Cassa.Forms.Pers.EditVendita();
                        //EditVendita formInformazioni = new EditVendita();
                        formInformazioni.VenditaInAtto = v;
                        formInformazioni.TipoOperazione = "Edit";
                        formInformazioni.Owner = this;
                        formInformazioni.VenditaEffettuata += FrmVenditaEffettuata;
                        formInformazioni.OpenVendita += Frm_OpenVendita;
                        formInformazioni.Show();
                    }

                }
                if (ConvenzioneAttiva != null)
                {
                    if (TipoPrenotazioneConvenzione == "stagionale")
                    {
                        // LA PRENOTAZIONE ESISTE GIA' E QUINDI VEDO DI ELIMINARLA
                        venditaTmp = Program.ClassePerOccupazione.GetSingolaVendita(posto.VenditaAssegnata.ID);
                        if (venditaTmp != null)
                        {
                            venditaTmp.Dettagli.ForEach(x => { Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(x); });
                            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(venditaTmp);
                            EventoRefreshSettore(null, null);
                            return;
                        }
                    }
                }
            }
            else
            {
                if (!SchedaVenditaAperta())
                {
                    if (ConvenzioneAttiva != null)
                    {
                        switch (TipoPrenotazioneConvenzione)
                        {
                            case "stagionale":
                                OperazioneVenditaAdOperatore(sender, e);
                                break;
                            case "nondisponibile":
                                OperazioneVenditaNonDisponibile(sender, e);
                                break;
                            case "operativa":
                                OperazioneVendita(sender, e);
                                break;
                            default:
                                OperazioneVendita(sender, e);
                                break;
                        }
                    }
                    else
                    {
                        OperazioneVendita(sender, e);
                    }
                }
                else
                {
                    //if (posto.PacchettoPredefinito.ID != 0)
                    //{
                    //    EditVendita frm = GetSchedaVendita() as EditVendita;
                    //    frm.AddProdottoCompleto(frm.VenditaInAtto, posto, frm.VenditaInAtto.Dal, frm.VenditaInAtto.Al);
                    //}
                }
            }
        }

        #region  Informazioni

        /// <summary>
        /// ATTENZIONE  !!!   METTERE EVENTO SULLA FORM DI EDIT DELLA VENDITA PER REFRESH DEL SETTORE
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

            #endregion

        #region vendita
        void OperazioneVendita(object sender, GridPostoImg.PostoEventArgs e)
        {
            Posto posto;
            if (e == null)
            {
                posto = new Posto() { ID = 0, Occupato = false, PacchettoPredefinito = new Pacchetto() { ID=0 } };
            }
            else
            {
                posto = e.Posto;
            }
            if (!posto.Occupato)
            {
                #region Creazione della Vendita 

                Vendita nuovaVendita = new Vendita();
                nuovaVendita.Provvisoria = true;
                nuovaVendita.Anno = dtaDal.Value.Year;
                nuovaVendita.ProgressivoAnno = 0;
                nuovaVendita.TipoVoce = new TipoVoceDettaglioContratto() { ID = 1 };// posto ombrellone (o cabina)
                nuovaVendita.Dal = dtaDal.Value;
                nuovaVendita.Al = DataFinePeriodo;
                nuovaVendita.DataScadenzaPreventivo = DateTime.Today.AddDays(7);
                nuovaVendita.PuntoVendita = Program.PuntoVenditaSelezionato;
                nuovaVendita.OperatoreCassa = Program.OperatoreAttivo;
                nuovaVendita.NominativoCliente = new Repository.Anagrafiche.Nominativo() { ID = 0 };

                if (ConvenzioneAttiva == null)
                    nuovaVendita.ConvenzioneOperatoreTuristico = new Convenzione() { ID = 1 };// CLIENTE PRIVATO
                else
                    nuovaVendita.ConvenzioneOperatoreTuristico = ConvenzioneAttiva;

                nuovaVendita.CanalediVendita = new CanaleDiVendita() { ID = 1 };// VENDITA ALLA CASSA
                nuovaVendita.IDListino = Program.ListinoInUso.ID;
                nuovaVendita.TariffaRilevata = 0;
                nuovaVendita.Sconto = 0;
                nuovaVendita.Annotazioni = "";
                nuovaVendita.Voucher = Program.VoucherImpostato;

                Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(nuovaVendita);

                if (ParametriGlobali.FinestraRichiestaServizio.ToLower() == "default")
                {
                    Cassa.Forms.Default.EditVendita frm = new Cassa.Forms.Default.EditVendita();
                    frm.Dal = dtaDal.Value;
                    frm.Al = DataFinePeriodo;
                    frm.VenditaEffettuata += FrmVenditaEffettuata;
                    frm.OpenVendita += Frm_OpenVendita;
                    if (ConvenzioneAttiva != null)
                        frm.ConvenzioneDaImpostare = ConvenzioneAttiva;
                    frm.TipoOperazione = "New";
                    if (frm.Dal.Date == DateTime.Today.Date) frm.TipoIncasso = "saldo";
                    if (nuovaVendita.TotaleNetto <= 200) frm.TipoIncasso = "saldo";
                    frm.VenditaInAtto = nuovaVendita;
                    if (posto.PacchettoPredefinito.ID != 0)
                    {
                        frm.AddProdottoCompleto(nuovaVendita, posto, nuovaVendita.Dal, nuovaVendita.Al);
                        if (Program.VoucherImpostato != "")
                        {
                            Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.SetImportoAZaroPerVoucher(nuovaVendita);
                            nuovaVendita = Program.ClassePerOccupazione.GetSingolaVendita(nuovaVendita.ID);
                            frm.VenditaInAtto = nuovaVendita;
                        }
                    }
                    frm.Owner = this;
                    frm.AzzeraVoucher += Frm_AzzeraVoucher;
                    frm.Show();
                }
                if (ParametriGlobali.FinestraRichiestaServizio.ToLower() == "lp")
                {
                    EditVendita frm = new Cassa.Forms.Pers.EditVendita();
                    frm.Dal = dtaDal.Value;
                    frm.Al = DataFinePeriodo;
                    frm.VenditaEffettuata += FrmVenditaEffettuata;
                    frm.OpenVendita += Frm_OpenVendita;
                    if (ConvenzioneAttiva != null)
                        frm.ConvenzioneDaImpostare = ConvenzioneAttiva;
                    frm.TipoOperazione = "New";
                    if (frm.Dal.Date == DateTime.Today.Date) frm.TipoIncasso = "saldo";
                    if (nuovaVendita.TotaleNetto <= 200) frm.TipoIncasso = "saldo";
                    frm.VenditaInAtto = nuovaVendita;
                    if (posto.PacchettoPredefinito.ID != 0)
                    {
                        frm.AddProdottoCompleto(nuovaVendita, posto, nuovaVendita.Dal, nuovaVendita.Al);
                        if (Program.VoucherImpostato != "")
                        {
                            Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.SetImportoAZaroPerVoucher(nuovaVendita);
                            nuovaVendita = Program.ClassePerOccupazione.GetSingolaVendita(nuovaVendita.ID);
                            frm.VenditaInAtto = nuovaVendita;
                        }
                    }
                    frm.Owner = this;
                    frm.AzzeraVoucher += Frm_AzzeraVoucher;
                    frm.Show();

                }
                #endregion
            }
            return;
        }

        private void Frm_AzzeraVoucher(object sender, EventArgs e)
        {
            lblVoucherAttivo.Text = "";
        }

        private void Frm_OpenVendita(object sender, VenditaEventArgs e)
        {
            MessageBox.Show("Verificare la prenotazione ed inserire la eventuale caparra.", "DR - Beach",MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            EditVendita formInformazioni = new EditVendita();
            formInformazioni.VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(e.Vendita.ID);
            formInformazioni.TipoOperazione = "Edit";
            formInformazioni.Owner = this;
            formInformazioni.VenditaEffettuata += FrmVenditaEffettuata;
            formInformazioni.OpenVendita += Frm_OpenVendita;
            formInformazioni.Show();
        }

        void OperazioneVenditaAdOperatore(object sender, GridPostoImg.PostoEventArgs e)
        {
            Posto posto = e.Posto;
            Pacchetto pk= new Pacchetto();
            if (!posto.Occupato)
            {
                if (posto.PacchettoPredefinito.ID==0)
                    pk = Program.ProxyProgramma.Pacchetti.Find(x=> x.Sigla.ToLower()=="oll");
                else
                    pk = posto.PacchettoPredefinito;

                RegistraPrenotazioneConvenzione(convenzioneTmp,posto,pk,dtaDal.Value.Date ,new DateTime(dtaDal.Value.Year,12,31));
                EventoRefreshSettore(null, null);
            }
            return;
        }

        void OperazioneVenditaNonDisponibile(object sender, GridPostoImg.PostoEventArgs e)
        {
            Posto posto = e.Posto;
            Pacchetto pk = new Pacchetto();
            if (!posto.Occupato)
            {
                if (posto.PacchettoPredefinito.ID == 0)
                    pk = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "oll");
                else
                    pk = posto.PacchettoPredefinito;

                RegistraPrenotazioneConvenzione(convenzioneTmp, posto, pk, new DateTime(dtaDal.Value.Year, 1, 1), new DateTime(dtaDal.Value.Year, 12, 31));
                EventoRefreshSettore(null, null);
            }
            return;
        }
        void FrmVenditaEffettuata(object sender, VenditaEventArgs e)
        {
            BtnGiornoClick(null, null);
            EventoRefreshSettore(null, null);
        }
        #endregion


        #endregion

        #region gestione della data
        private void BtnGiornoClick(object sender, EventArgs e)
        {

            if (chkLockData.Checked) 
            {
                EventoRefreshSettore(null, null);
                return; 
            }


            if (DateTime.Today.Date < Program.configFile.InizioStagione)
            {
                dtaDal.Value = Program.configFile.InizioStagione;
            }
            else
            {
                dtaDal.Value = DateTime.Today.Date;
            }

            DataFinePeriodo = dtaDal.Value;
            EventoRefreshSettore(null, null);
        }
        private void NumGiorniValueChanged(object sender, EventArgs e)
        {

        }
        private void DtaDalValueChanged(object sender, EventArgs e)
        {
            DataFinePeriodo = dtaDal.Value.Date;

            if (dtaDal.Value.Date == DateTime.Now.Date)
            {
                this.BackColor = System.Drawing.Color.White;
            }
            else
            {
                this.BackColor = System.Drawing.Color.Coral;
            }

            lblGiornoDal.Text = System.Threading.Thread.CurrentThread.CurrentUICulture.DateTimeFormat.GetDayName(dtaDal.Value.Date.DayOfWeek);

        }

        private void DtaAlValueChanged(object sender, EventArgs e)
        {
        }

        #endregion

        private void btnPeriodo_Click(object sender, EventArgs e)
        {
            

            string strInputDal = Microsoft.VisualBasic.Interaction.InputBox("Inserire data INIZIALE.", "Visualizza periodo", dtaDal.Value.ToShortDateString());
            if (strInputDal == "") return;

            DateTime dataIniziale;
            if (DateTime.TryParse(strInputDal, out dataIniziale))
            {
                dtaDal.Value = dataIniziale;
            }
            else
                return;
            
            
            string strInput = Microsoft.VisualBasic.Interaction.InputBox("Inserire data finale oppure numero giorni.", "Visualizza periodo");
            if (strInput=="") strInput="1";

            DateTime dataInserita;
            int numeroGiorni=0;

            if (DateTime.TryParse(strInput, out dataInserita))
            {
                if (dtaDal.Value.Date.Subtract(dataInserita).Days > 0) dataInserita = dtaDal.Value.Date;
                if (dataInserita.Subtract(dtaDal.Value.Date).Days > 366) dataInserita = dtaDal.Value.Date;
            }
            else
            {
                if (Int32.TryParse(strInput, out numeroGiorni))
                    dataInserita = dtaDal.Value.Date.AddDays(numeroGiorni - 1);
                else
                    dataInserita = dtaDal.Value.Date;
            }
            DataFinePeriodo = dataInserita;


            // ora cerco di capire se esistono delle tariffe stagionali per il numero delle notti
            IntervalloGiorni intervallo;
            intervallo = Program.ProxyProgramma.IntervalloFromDate(dataIniziale, DataFinePeriodo, true);


            EventoRefreshSettore(null, EventArgs.Empty);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblOrario.Text = DateTime.Now.ToShortTimeString();
        }

        private void btnPianoOmbrelloni_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            
            DateTime iniziostagione = Program.configFile.InizioStagione;

           if (iniziostagione < DateTime.Today.Date)
           { 
                iniziostagione = DateTime.Today.Date; 
           }

            dtaDal.Value = iniziostagione;

            DataFinePeriodo = Program.configFile.FineStagione;

            EventoRefreshSettore(null, EventArgs.Empty);
        }

        private void btnAlto_Click(object sender, EventArgs e)
        {
            Settore s = (tabSettori.SelectedTab.Tag as Settore);
            Panel pannello = tabSettori.TabPages["settore:" + s.ID.ToString()].Controls["pannello:" + s.ID.ToString()] as Panel;
            GridPostoImg griglia = pannello.Controls["picture" + s.ID.ToString()] as GridPostoImg;

            int proxY = griglia.Top + (pannello.Height / 6);

            griglia.Top = griglia.Top + (pannello.Height / 6);

            if (proxY > 0)
                griglia.Top = 0;
            else
                griglia.Top = proxY;

            saveOrigine = griglia.Location;

        }

        private void btnBasso_Click(object sender, EventArgs e)
        {
            Settore s = (tabSettori.SelectedTab.Tag as Settore);
            Panel pannello = tabSettori.TabPages["settore:" + s.ID.ToString()].Controls["pannello:" + s.ID.ToString()] as Panel;
            GridPostoImg griglia = pannello.Controls["picture" + s.ID.ToString()] as GridPostoImg;

            int proxY = griglia.Top - (pannello.ClientSize.Height / 6);

            if (proxY < (pannello.ClientSize.Height - griglia.Height))
                griglia.Top = pannello.ClientSize.Height - griglia.Height;
            else
                griglia.Top = proxY;

            saveOrigine = griglia.Location;

        }

        private void ViewMappaGiornaliera_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Siete sicuri di voler chiudere il programma ?", "Chiusura programma", MessageBoxButtons.YesNo, MessageBoxIcon.Question)== System.Windows.Forms.DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            
        }

        private void rendicontoParzialeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XonXoffLibrary.XonXoff.IstesECR ecr = new XonXoffLibrary.XonXoff.IstesECR();
            ecr.Server = Program.PuntoVenditaSelezionato.IpKube;
            ecr.Port = Program.PuntoVenditaSelezionato.PortaKube;
            ecr.InviaAdECR("1f");

        }
        void FrmConvenzioneSelezionata(object sender, SelezionaConvenzione.SelectedEventArgs e)
        {
            ConvenzioneAttiva = e.Convenzione;
            TipoPrenotazioneConvenzione = "stagionale";
        }

        void FrmConvenzioneSelezionataOperativa(object sender, SelezionaConvenzione.SelectedEventArgs e)
        {
            ConvenzioneAttiva = e.Convenzione;
            TipoPrenotazioneConvenzione = "operativa";
        }

        private void btnLg_Click(object sender, EventArgs e)
        {
            
            OperazioneVendita(null, null);
        }

        private void mostraNascondoListinoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cboListino.Visible = !cboListino.Visible;
        }

        private void presenzeConNomiToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DateTime saveData = dtaDal.Value.Date;
            string data = Microsoft.VisualBasic.Interaction.InputBox("Inserire la data da stampare", "Satampa presenze", DateTime.Today.Date.ToShortDateString());
            if (data == "") return;

            DateTime dataStampa;

            try
            {
                dataStampa = Convert.ToDateTime(data);
            }
            catch (Exception)
            {
                return;
            }

            string impiantoIniziale = Microsoft.VisualBasic.Interaction.InputBox("Inserire l'impianto iniziale", "Satampa presenze", "");
            if (impiantoIniziale == "") return;

            string impiantoFinale = Microsoft.VisualBasic.Interaction.InputBox("Inserire l'impianto finale", "Stampa presenze", "");
            if (impiantoFinale == "") return;


            dtaDal.Value = dataStampa.Date;

            tipoMappa = "nomi";
            Settore s = tabSettori.SelectedTab.Tag as Settore;

            s = Program.ProxyProgramma.Settori.Find(x => x.ID == s.ID);

            saveImpianto = Convert.ToInt32(impiantoIniziale) - 1;
            saveImpiantoFinale = Convert.ToInt32(impiantoFinale);
            DisegnaSingoloSettore(s);
            Panel pannello = tabSettori.TabPages["settore:" + s.ID.ToString()].Controls["pannello:" + s.ID.ToString()] as Panel;
            (pannello.Controls["picture" + s.ID.ToString()] as GridPostoImg).StampaMappaNonRidimensionata(s.DescrizioneCompleta, dtaDal.Value);
            tipoMappa = "occupazione";
            saveImpianto = 0;
            saveImpiantoFinale = 1000;
            dtaDal.Value = saveData;
            DisegnaSingoloSettore(s);
        }
        private void pianoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DateTime saveData = dtaDal.Value.Date;
            string data = Microsoft.VisualBasic.Interaction.InputBox("Inserire la data da stampare", "Satampa presenze", DateTime.Today.Date.ToShortDateString());
            if (data == "") return;

            DateTime dataStampa;

            try
            {
                dataStampa = Convert.ToDateTime(data);
            }
            catch (Exception)
            {
                return;
            }

            string impiantoIniziale = Microsoft.VisualBasic.Interaction.InputBox("Inserire l'impianto iniziale", "Satampa presenze", "");
            if (impiantoIniziale == "") return;

            string impiantoFinale = Microsoft.VisualBasic.Interaction.InputBox("Inserire l'impianto finale", "Stampa presenze", "");
            if (impiantoFinale == "") return;


            dtaDal.Value = dataStampa.Date;

            tipoMappa = "occupazione";
            Settore s = tabSettori.SelectedTab.Tag as Settore;

            s = Program.ProxyProgramma.Settori.Find(x => x.ID == s.ID);

            saveImpianto = Convert.ToInt32(impiantoIniziale) - 1;
            saveImpiantoFinale = Convert.ToInt32(impiantoFinale);


            DisegnaSingoloSettore(s);

            Panel pannello = tabSettori.TabPages["settore:" + s.ID.ToString()].Controls["pannello:" + s.ID.ToString()] as Panel;
            (pannello.Controls["picture" + s.ID.ToString()] as GridPostoImg).StampaMappa(s.DescrizioneCompleta, dtaDal.Value);

            tipoMappa = "occupazione";

            saveImpianto = 0;
            saveImpiantoFinale = 1000;

            dtaDal.Value = saveData;

            DisegnaSingoloSettore(s);

        }

        private void presenzeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DateTime saveData = dtaDal.Value.Date;
            string data = Microsoft.VisualBasic.Interaction.InputBox("Inserire la data da stampare", "Satampa presenze", DateTime.Today.Date.ToShortDateString());
            if (data == "") return;

            DateTime dataStampa;

            try
            {
                dataStampa = Convert.ToDateTime(data);
            }
            catch (Exception)
            {
                return;
            }

            string impiantoIniziale = Microsoft.VisualBasic.Interaction.InputBox("Inserire l'impianto iniziale", "Satampa presenze", "");
            if (impiantoIniziale == "") return;

            string impiantoFinale = Microsoft.VisualBasic.Interaction.InputBox("Inserire l'impianto finale", "Stampa presenze", "");
            if (impiantoFinale == "") return;


            dtaDal.Value = dataStampa.Date;

            tipoMappa = "presenze";
            Settore s = tabSettori.SelectedTab.Tag as Settore;

            s = Program.ProxyProgramma.Settori.Find(x => x.ID == s.ID);

            saveImpianto = Convert.ToInt32(impiantoIniziale) - 1;
            saveImpiantoFinale = Convert.ToInt32(impiantoFinale);


            DisegnaSingoloSettore(s);

            Panel pannello = tabSettori.TabPages["settore:" + s.ID.ToString()].Controls["pannello:" + s.ID.ToString()] as Panel;
            (pannello.Controls["picture" + s.ID.ToString()] as GridPostoImg).StampaMappa(s.DescrizioneCompleta, dtaDal.Value);

            tipoMappa = "occupazione";

            saveImpianto = 0;
            saveImpiantoFinale = 1000;
            dtaDal.Value = saveData;

            DisegnaSingoloSettore(s);

        }

        private void cHIUSURAToolStripMenuItem_Click(object sender, EventArgs e)
        {

            ListaIncassi frm = new ListaIncassi();
            frm.Owner = this;
            frm.IDPuntoVendita = Program.PuntoVenditaSelezionato.ID;
            frm.Show();

        }

        private void statisticheToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Statistiche frm = new Statistiche();
            frm.Show();

        }

        private void cercaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Ricerca();
        }

        void Ricerca()
        {
            CercaVendite frm = new CercaVendite();
            frm.VenditaSelezionata += Frm_VenditaSelezionata;
            frm.VenditaIspezionata += Frm_VenditaIspezionata;
            frm.RicercaChiusa += Frm_RicercaChiusa;
            frm.Owner = this;
            frm.Show();
        }

        private void Frm_RicercaChiusa(object sender, EventArgs e)
        {
            BtnGiornoClick(null, null);
        }

        private void Frm_VenditaIspezionata(object sender, CercaVendite.RicercaEventArgs e)
        {
            try
            {
                foreach (TabPage item in tabSettori.TabPages)
                {
                    Settore s = item.Tag as Settore;
                    if (s.Equals(e.Vendita.DettagliIsProdotto[0].Settore))
                    {
                        DataFinePeriodo = e.Vendita.Al;
                        dtaDal.Value = e.Vendita.Dal;
                        tabSettori.SelectedTab = item;
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        private void Frm_VenditaSelezionata(object sender, CercaVendite.RicercaEventArgs e)
        {
            if (ParametriGlobali.FinestraRichiestaServizio.ToLower() == "default")
            {
                Cassa.Forms.Default.EditVendita formInformazioni = new Cassa.Forms.Default.EditVendita();
                //EditVendita formInformazioni = new EditVendita();
                formInformazioni.VenditaInAtto = e.Vendita;
                formInformazioni.TipoOperazione = "Edit";
                formInformazioni.Owner = this;
                formInformazioni.VenditaEffettuata += FrmVenditaEffettuata;
                formInformazioni.OpenVendita += Frm_OpenVendita;
                formInformazioni.Show();
            }
            if (ParametriGlobali.FinestraRichiestaServizio.ToLower() == "lp")
            {
                Cassa.Forms.Pers.EditVendita formInformazioni = new Cassa.Forms.Pers.EditVendita();
                //EditVendita formInformazioni = new EditVendita();
                formInformazioni.VenditaInAtto = e.Vendita;
                formInformazioni.TipoOperazione = "Edit";
                formInformazioni.Owner = this;
                formInformazioni.VenditaEffettuata += FrmVenditaEffettuata;
                formInformazioni.OpenVendita += Frm_OpenVendita;
                formInformazioni.Show();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Ricerca();
        }

        private void convenzioneStagionaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SelezionaConvenzione frm = new SelezionaConvenzione();
            frm.ConvenzioneSelezionata += FrmConvenzioneSelezionata;
            frm.Show();
        }

        private void modalitàNormaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConvenzioneAttiva = null;
        }

        private void sceltaConvenzioneOperativaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SelezionaConvenzione frm = new SelezionaConvenzione();
            frm.ConvenzioneSelezionata += FrmConvenzioneSelezionataOperativa;
            frm.Show();
        }

        private void pianoOmbrelloniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Lsg.PianoOmbrelloni frm = new Lsg.PianoOmbrelloni();
            frm.DataIniziale = DateTime.Today.Date.Subtract(new TimeSpan(7, 0, 0, 0));
            frm.Show();

        }

        private void unioneDiDueVenditeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UnioneVendite frm = new UnioneVendite();
            frm.Owner = this;
            frm.Show();

        }

        private void odsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Ods.OrdiniDiServizio frm = new Ods.OrdiniDiServizio();
            frm.Owner = this;
            frm.Show();
        }

        private void controlloContabileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Ods.ListaPrenotazioni frm = new Ods.ListaPrenotazioni();
            frm.Owner = this;
            frm.Show();
        }

        private void lblVenditaX_Click(object sender, EventArgs e)
        {

        }

        private void peekColoreToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void peekColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.ShowDialog();
            MessageBox.Show(Conversion.Hex(cd.Color.ToArgb()));
        }

        private void xToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ZoomFactor = 1;
            DisegnaSingoloSettore(Program.SettoreAttivo);
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            ZoomFactor *= 0.5f;
            DisegnaSingoloSettore(Program.SettoreAttivo);

        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            ZoomFactor *= 0.7f;
            DisegnaSingoloSettore(Program.SettoreAttivo);

        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            ZoomFactor *= 0.9f;
            DisegnaSingoloSettore(Program.SettoreAttivo);

        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            ZoomFactor *= 1.1f;
            DisegnaSingoloSettore(Program.SettoreAttivo);

        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            ZoomFactor *= 1.3f;
            DisegnaSingoloSettore(Program.SettoreAttivo);

        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            ZoomFactor *= 1.5f;
            DisegnaSingoloSettore(Program.SettoreAttivo);

        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            ZoomFactor *= 1.7f;
            DisegnaSingoloSettore(Program.SettoreAttivo);

        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {
            ZoomFactor *= 2f;
            DisegnaSingoloSettore(Program.SettoreAttivo);

        }

        private bool SchedaVenditaAperta()
        {
            FormCollection fc = Application.OpenForms;
            foreach (Form frm in fc)
            {
                if (frm.Name == "EditVendita")
                {
                    return true;
                }
            }
            return false;
        }

        private Form GetSchedaVendita()
        {
            FormCollection fc = Application.OpenForms;
            foreach (Form frm in fc)
            {
                if (frm.Name == "EditVendita")
                {
                    return frm;
                }
            }
            return null;
        }

        private void nonDisponibileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Convenzione convNonDisponibile = Program.ProxyProgramma.Convenzioni.Find(x => x.Insegna.ToLower() == "(non disponibile)");
            if (convNonDisponibile == null)
            {
                Convenzione c = new Convenzione()
                {
                    Insegna = "(non disponibile)",
                    RagSoc1 = "(non disponibile)",
                    RagSoc2 = "",
                    Colore = System.Drawing.Color.DarkBlue
                };
                Program.ProxyProgramma.RepositoryAttivo.RepoAna.Save(c);
                Program.ProxyProgramma.Convenzioni.Add(c);
                convNonDisponibile = c;
            }


            ConvenzioneAttiva = convNonDisponibile;
            TipoPrenotazioneConvenzione = "nondisponibile";

        }

        private void stampaVenditeDaInternetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormListaVenditeInternet frm = new FormListaVenditeInternet();
            frm.ShowDialog();
        }

        private void scontrinoLiberoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ScontrinoLibero frm = new ScontrinoLibero();
            frm.ShowDialog();
        }

        private void fatturazioneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListaDaFatturare frm = new ListaDaFatturare();
            frm.Owner = this;
            frm.Show();
        }

        private void archivioFattureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListaFatture frm = new ListaFatture();
            frm.Show();

        }

        private void btnGetVoucher_Click(object sender, EventArgs e)
        {
            string codiceVoucher = Microsoft.VisualBasic.Interaction.InputBox("Inserire codice del voucher.", "Info voucher", "");

            Voucher voucher = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetInfoVoucher(codiceVoucher);
            if (voucher.Valido)
            {
                if (voucher.Dal < DateTime.Today)
                { dtaDal.Value = DateTime.Today; }
                else
                { dtaDal.Value = voucher.Dal; }
                
                DataFinePeriodo = voucher.Al;

                
                lblVoucherAttivo.Text = voucher.Codice;

                EventoRefreshSettore(null, EventArgs.Empty);
            }
            else
            {
                
                lblVoucherAttivo.Text = "";
            }

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void lblVoucherAttivo_Click(object sender, EventArgs e)
        {

        }

        private void lblVoucherAttivo_TextChanged(object sender, EventArgs e)
        {
            Program.VoucherImpostato = lblVoucherAttivo.Text;
        }

        private void lblPostoX_Click(object sender, EventArgs e)
        {

        }

        private void btnPack_Click(object sender, EventArgs e)
        {
            string codicePack = Microsoft.VisualBasic.Interaction.InputBox("Inserire codice del pacK da vendere.", "Info pack", "");
            Pack pack = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetInfoPack(codicePack);

            InfoPack frm = new InfoPack();
            frm.VendiPack += Frm_VendiPack;
            frm.PackToInfo = pack;
            frm.ShowDialog();

        }

        private void Frm_VendiPack(object sender, PackEventArgs e)
        {
            Program.DescrizionePackInVendita = e.PackToSell.Codice;
            OperazioneVendita(null, null);
        }

        private void lblVenditaX_Click_1(object sender, EventArgs e)
        {

        }

        private void lblDataFinePeriodo_Click(object sender, EventArgs e)
        {

        }

        private void lblDataFinePeriodo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                lblGiornoAl.Text = System.Threading.Thread.CurrentThread.CurrentUICulture.DateTimeFormat.GetDayName(DataFinePeriodo.Date.DayOfWeek); 
            }
            catch (Exception)
            {
                lblGiornoAl.Text = "";
            }

        }

        private void graficaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
