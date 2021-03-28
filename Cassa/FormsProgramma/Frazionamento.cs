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
using Repository.Mappa;
using Repository.Pacchetti;
using Repository.Occupazione;

namespace Cassa.FormsProgramma
{
    public partial class Frazionamento : Form
    {
        #region eventi personalizzati
        public class FrazionamentoEventArgs : EventArgs
        {
            public List<DettaglioVendita> DettagliSelezionati { get; set; }
            public Vendita Vendita { get; set; }
            public FrazionamentoEventArgs()
            {
                DettagliSelezionati = new List<DettaglioVendita>();
                Vendita = new Vendita();
            }
        }
        public event EventHandler<FrazionamentoEventArgs> DettagliSelezionati;
        #endregion

        public enum TipoOperazione
        { 
            Frazionamento,
            CambioPosto,
            RiFrazionamento
        }
        public TipoOperazione Operazione { get; set; }
        public DateTime DataLimiteMin { get; set; }
        public DateTime DataLimiteMax { get; set; }
        public Vendita Vendita { get; set; }
        public Vendita VenditaDaEvidenziare { get; set; }
        public List<DettaglioVendita> Dettagli = new List<DettaglioVendita>();
        private List<DettaglioVendita> DataSourceDettagli
        {
            get
            {
                List<DettaglioVendita> lista = new List<DettaglioVendita>();
                if (Vendita != null)
                {
                    Vendita.DettagliIsProdotto.ForEach(x =>
                    {
                        lista.Add(x);
                    });
                    Vendita.DettagliIsAccessorio.ForEach(x =>
                    {
                        lista.Add(x);
                    });
                }
                return lista;
            }
        }


        Point saveOrigine = new Point(0, 0);




        Pacchetto mPacchettoSelected;
        private Pacchetto PacchettoSelected
        {
            get
            {
                return mPacchettoSelected;
            }
            set
            {
                mPacchettoSelected = value;
                btnOLLg.BackColor = SystemColors.Control;
                btnOLSg.BackColor = SystemColors.Control;
                btnOSSg.BackColor = SystemColors.Control;
                btnGAZg.BackColor = SystemColors.Control;
                btnOZAg.BackColor = SystemColors.Control;

                if (PacchettoSelected == null)
                {
                }
                else
                {

                    switch (PacchettoSelected.Sigla.ToLower())
                    {
                        case "oll":
                            btnOLLg.BackColor = Color.Green;
                            break;
                        case "ols":
                            btnOLSg.BackColor = Color.Green;
                            break;
                        case "oss":
                            btnOSSg.BackColor = Color.Green;
                            break;
                        case "oza":
                            btnOZAg.BackColor = Color.Green;
                            break;
                        case "gaz":
                            btnGAZg.BackColor = Color.Green;
                            break;
                        default:
                            break;
                    }
                }
            }
        }








        //Posto postoSelected;

        //private List<IntervalloGiorni> listaIntervalli;
        //private List<Tariffa> listaTariffe;
        //private List<Stagionalita> listaStagionalita;
        //private List<Periodi> listaPeriodi;


        public Frazionamento()
        {
            InitializeComponent();
        }

        private void Frazionamento_Load(object sender, EventArgs e)
        {
            dtaDal.MinDate = DataLimiteMin.Date;
            dtaDal.MaxDate = DataLimiteMax.Date;
            dtaAl.MinDate = DataLimiteMin.Date;
            dtaAl.MaxDate = DataLimiteMax.Date;
            dtaDal.Value = DataLimiteMin.Date;

            dataRepeater1.DataSource = null;
            dataRepeater1.DataSource = DataSourceDettagli;

            CostruzioneSettori(Program.PuntoVenditaSelezionato.Settori);

            numericSpiaggia1.ValueChanged += LateNumSpiaggia_ValueChanged;

            ImpostaValoriGioni(DataLimiteMin, DataLimiteMax);
        }

        private void LateNumSpiaggia_ValueChanged(object sender, EventArgs e)
        {
            dtaAl.Value = dtaDal.Value.Date.AddDays(numericSpiaggia1.Value - 1);
            DisegnaSingoloSettore(tabSettori.SelectedTab.Tag as Settore);
        }

        void ImpostaValoriGioni(DateTime dataDal, DateTime dataAl)
        {
            numericSpiaggia1.MinValue = 1;
            numericSpiaggia1.MaxValue = dataAl.Subtract(dataDal.Date).Days + 1;
            numericSpiaggia1.Value = 1;
        }

        #region Disegno dei Settori
        private void CostruzioneSettori(List<Settore> listaSettori)
        {
            tabSettori.TabPages.Clear();
            foreach (Settore settore in listaSettori)
            {
                tabSettori.TabPages.Add("settore:" + settore.ID.ToString(), settore.Zona.Descrizione + " - " + settore.Descrizione);
                Panel pannello = new Panel();
                pannello.Name = "pannello:" + settore.ID.ToString();
                tabSettori.TabPages["settore:" + settore.ID.ToString()].Controls.Add(pannello);
                tabSettori.TabPages["settore:" + settore.ID.ToString()].Tag = settore;
                pannello.Dock = DockStyle.Fill;
                DisegnaSingoloSettore(settore);
            }

            tabSettori.Selected += TabSettoriSelected;
        }

        void TabSettoriSelected(object sender, TabControlEventArgs e)
        {
            DisegnaSingoloSettore(tabSettori.SelectedTab.Tag as Settore);
        }

        private void DisegnaSingoloSettore(Settore settore)
        {
            Panel pannello = tabSettori.TabPages["settore:" + settore.ID.ToString()].Controls["pannello:" + settore.ID.ToString()] as Panel;
            pannello.Controls.Clear();

            List<Posto> lposti = Program.ClassePerOccupazione.GetDisponibilita(dtaDal.Value.Date, dtaAl.Value.Date, settore);

            List<ElementoGrafico> lgrafica = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetElementiGrafici(settore);

            GridPostoImg g = new GridPostoImg();
            g.Name = "picture" + settore.ID.ToString();
            g.ListaPosti = lposti;
            g.ElementiGrafici = lgrafica;
            //g.SizePosti = new Size(30, 50);
            g.OrigineDisegnoPosti = new Point(0, 0);

            g.DataDaVisualizzare = dtaAl.Value.Date;
            if (VenditaDaEvidenziare!=null)
                g.VenditaDaEvidenziare = VenditaDaEvidenziare;

            g.DrawListaPosti();
            g.Location = saveOrigine;


            int wmax = (int)lposti.Max(x => (x.Origine.X + x.Dimensioni.Width)) + 1;
            int hmax = (int)lposti.Max(x => (x.Origine.Y + x.Dimensioni.Height)) + 1;

            int wmax1 = 0;
            int hmax1 = 0;
            if (lgrafica.Count > 0)
            {
                wmax1 = (int)lgrafica.Max(x => (x.Origine.X + x.Dimensioni.Width)) + 1;
                hmax1 = (int)lgrafica.Max(x => (x.Origine.Y + x.Dimensioni.Height)) + 1;
            }


            g.Size = new Size(Math.Max(wmax, wmax1), Math.Max(hmax, hmax1));

            pannello.Controls.Add(g);

            g.MouseClick += GMouseClick;
            //g.MouseMove += GMouseMove;
        }


        #endregion

        #region gestione della data
        
        private void DtaDalValueChanged(object sender, EventArgs e)
        {
        }
        
        #endregion

        private void DataRepeater1DrawItem(object sender, Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventArgs e)
        {
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazione).Dettaglio = Dettagli[e.DataRepeaterItem.ItemIndex];
        }

        void GMouseClick(object sender, GridPostoImg.PostoEventArgs e)
        {
            Posto posto = e.Posto;
            Pacchetto pacchetto;
            if (PacchettoSelected == null)
            {
                if (posto.PacchettoPredefinito == null | posto.PacchettoPredefinito.ID == 0)
                {
                    MessageBox.Show("Impostare pacchetto di vendita", "Frazionamento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                    pacchetto = posto.PacchettoPredefinito.Clone();
            }
            else
            {
                pacchetto = PacchettoSelected.Clone();
            }

            bool accettaPosto = true;


            if (VenditaDaEvidenziare == null)
            {
                if (posto.Occupato) accettaPosto = false;
            }

            if (VenditaDaEvidenziare != null)
            {
                if (posto.Occupato && !VenditaDaEvidenziare.Equals(posto.VenditaAssegnata))
                {
                    accettaPosto = false;
                }
            }
            
            if (accettaPosto)
            {
                if (Dettagli.Count > 0)
                {
                    // SE E' STATO COMPLETATO IL PERIODO, NON RITORNARE NIENTE
                    if (Dettagli.Max(x => x.Al) == DataLimiteMax.Date)
                        return;
                }

                if ((dtaDal.Value.Date >= DataLimiteMin.Date) && (dtaAl.Value.Date <= DataLimiteMax.Date))
                {

                    DateTime ultimogiornoutile = GetUltimoGiornoUtile(dtaDal.Value.Date, posto);
                    if (ultimogiornoutile == new DateTime(1899, 12, 31)) return;
                    if (ultimogiornoutile > DataLimiteMax.Date) ultimogiornoutile = DataLimiteMax;

                    Program.InputData.Title = "Frazionamento";
                    Program.InputData.Message = "Ho trovato questa data per il frazionamento, vuoi usarne una diversa?";
                    Program.InputData.MinDate = dtaDal.Value.Date;
                    Program.InputData.MaxDate = ultimogiornoutile;
                    Program.InputData.DefaultDate = ultimogiornoutile;
                    Program.InputData.ShowDialog();

                    if (!Program.InputData.SelectedDate.HasValue)
                    {
                        return;
                    }

                    ultimogiornoutile = Program.InputData.SelectedDate.Value.Date;


                    DettaglioVendita dv = new DettaglioVendita()
                    {
                        Dal = dtaDal.Value.Date,
                        Al = ultimogiornoutile,
                        InsegnaPosto = posto.Insegna,
                        Posizione = posto.Posizione,
                        Riga = posto.Riga,
                        Colonna = posto.Colonna,
                        Settore = posto.Settore,
                        Pacchetto = pacchetto
                    };

                    Dettagli.Add(dv);
                    dataRepeater1.DataSource = null;
                    dataRepeater1.DataSource = DataSourceDettagli;
                    if (dv.Al.AddDays(1) <= DataLimiteMax.Date)
                    {
                        dtaDal.MinDate = dv.Al.AddDays(1);
                        ImpostaValoriGioni(dv.Al.AddDays(1), DataLimiteMax.Date);
                    }
                    // SE E' STATO COMPLETATO IL PERIODO, NASCONDI I SELETTORI DELLE DATE
                    if (dv.Al.Date == DataLimiteMax.Date)
                    {
                        panelDate.Visible = false;
                        btnConferma.Visible = true;
                    }

                }
            }

        }

        private DateTime GetUltimoGiornoUtile(DateTime da, Posto posto)
        {
            DateTime d=Program.ClassePerOccupazione.GetDataFineDisponibilita(da,posto);
            return d;
        }

        private void BtnLeftClick(object sender, EventArgs e)
        {
            Settore s = (tabSettori.SelectedTab.Tag as Settore);
            Panel pannello = tabSettori.TabPages["settore:" + s.ID.ToString()].Controls["pannello:" + s.ID.ToString()] as Panel;
            GridPostoImg griglia = pannello.Controls["picture" + s.ID.ToString()] as GridPostoImg;

            int proxX = griglia.Left + (pannello.Width / 3);

            griglia.Left = griglia.Left + (pannello.Width / 3);

            if (proxX > 0)
                griglia.Left = 0;
            else
                griglia.Left = proxX;

            saveOrigine = griglia.Location;
        }

        private void Button3Click(object sender, EventArgs e)
        {
            Settore s = (tabSettori.SelectedTab.Tag as Settore);
            Panel pannello = tabSettori.TabPages["settore:" + s.ID.ToString()].Controls["pannello:" + s.ID.ToString()] as Panel;
            GridPostoImg griglia = pannello.Controls["picture" + s.ID.ToString()] as GridPostoImg;

            int proxX = griglia.Left - (pannello.ClientSize.Width / 3);

            if (proxX < (pannello.ClientSize.Width - griglia.Width))
                griglia.Left = pannello.ClientSize.Width - griglia.Width;
            else
                griglia.Left = proxX;

            saveOrigine = griglia.Location;
        }

        private void BtnResetClick(object sender, EventArgs e)
        {
            
            Dettagli.Clear();
            dataRepeater1.DataSource = null;
            dataRepeater1.DataSource = DataSourceDettagli;

            dtaDal.MinDate = DataLimiteMin.Date;
            dtaDal.MaxDate = DataLimiteMax.Date;
            dtaAl.MinDate = DataLimiteMin.Date;
            dtaAl.MaxDate = DataLimiteMax.Date;

            dtaDal.Value = DataLimiteMin.Date;

            ImpostaValoriGioni(DataLimiteMin, DataLimiteMax);

            panelDate.Visible = true;
            btnConferma.Visible = false;

        }

        private void BtnConfermaClick(object sender, EventArgs e)
        {
            if (DettagliSelezionati != null)
            {
                if (Dettagli.Max(x => x.Al.Date) == DataLimiteMax.Date)
                {
                    DettagliSelezionati(this, new FrazionamentoEventArgs() { DettagliSelezionati = this.Dettagli, Vendita = this.Vendita });
                    Close();
                }
            }
        }

        private void BtnDeleteLastOneClick(object sender, EventArgs e)
        {
            if (Dettagli.Count>0) Dettagli.Remove(Dettagli.Last());
            dataRepeater1.DataSource = null;
            dataRepeater1.DataSource = DataSourceDettagli;

            panelDate.Visible = true;
            btnConferma.Visible = false;

        }

        private void btnOLLg_Click(object sender, EventArgs e)
        {
            PacchettoSelected = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "oll");

        }

        private void btnOLSg_Click(object sender, EventArgs e)
        {
            PacchettoSelected = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "ols");

        }

        private void btnOSSg_Click(object sender, EventArgs e)
        {
            PacchettoSelected = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "oss");

        }

        private void btnGAZg_Click(object sender, EventArgs e)
        {
            PacchettoSelected = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "gaz");

        }

        private void btnOZAg_Click(object sender, EventArgs e)
        {
            PacchettoSelected = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "oza");

        }


    }
}
