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
using Repository.Mappa;
using Repository.Occupazione;
using Repository.Pacchetti;
using Repository.Anagrafiche;

namespace Cassa.FormsProgramma
{
    public partial class MappaSemplice : Form
    {
        public enum TipoOperazione
        { 
            Frazionamento,
            CambioPosto,
            RiFrazionamento
        }

        Point saveOrigine = new Point(0, 0);

        public DateTime DataLimiteMin { get; set; }
        public DateTime DataLimiteMax { get; set; }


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
                if (PacchettoSelected == null)
                {
                    btnSelezionaPacchetto.Text = "";
                    btnSelezionaPacchetto.BackColor = Color.White;
                }
                else
                {
                    btnSelezionaPacchetto.Text = PacchettoSelected.Sigla;
                    btnSelezionaPacchetto.BackColor = PacchettoSelected.Colore;
                }
            }
        }

        //Posto postoSelected;

        //private List<IntervalloGiorni> listaIntervalli;
        //private List<Tariffa> listaTariffe;
        //private List<Stagionalita> listaStagionalita;
        //private List<Periodi> listaPeriodi;


        public MappaSemplice()
        {
            InitializeComponent();
        }

        private void MappaSemplice_Load(object sender, EventArgs e)
        {
            dtaDal.MinDate = DataLimiteMin.Date;
            dtaDal.MaxDate = DataLimiteMax.Date;
            dtaAl.MinDate = DataLimiteMin.Date;
            dtaAl.MaxDate = DataLimiteMax.Date;
            dtaDal.Value = DataLimiteMin.Date;

           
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
            numericSpiaggia1.Value = numericSpiaggia1.MaxValue;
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
            g.VenditaDaEvidenziare = null;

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

      

        void GMouseClick(object sender, GridPostoImg.PostoEventArgs e)
        {
            Posto posto = e.Posto;
            Pacchetto pacchetto;
            if (PacchettoSelected == null)
            {
                pacchetto = posto.PacchettoPredefinito.Clone();
            }
            else
            {
                pacchetto = PacchettoSelected.Clone();
            }

            bool accettaPosto = true;

            
            if (accettaPosto)
            {

            }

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
            
            dtaDal.MinDate = DataLimiteMin.Date;
            dtaDal.MaxDate = DataLimiteMax.Date;
            dtaAl.MinDate = DataLimiteMin.Date;
            dtaAl.MaxDate = DataLimiteMax.Date;

            dtaDal.Value = DataLimiteMin.Date;

            ImpostaValoriGioni(DataLimiteMin, DataLimiteMax);

            panelDate.Visible = true;

        }

      
        private void btnSelezionaPacchetto_Click(object sender, EventArgs e)
        {
            SelezionaPacchetto frm = new SelezionaPacchetto();
            frm.PacchettoSelezionato += frm_PacchettoSelezionato;
            frm.Show();
        }

        void frm_PacchettoSelezionato(object sender, SelezionaPacchetto.SelectedEventArgs e)
        {
            PacchettoSelected = e.Pacchetto;
        }

    }
}
