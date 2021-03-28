using Repository.Anagrafiche;
using Repository.Listini;
using Repository.Mappa;
using Repository.Pacchetti;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Cassa
{
    public partial class Form1 : Form
    {

        Pacchetto mPacchettoSelected;

        private Pacchetto PacchettoSelected
        {
            get 
            { 
                return mPacchettoSelected; 
            }
            set 
            { 
                mPacchettoSelected= value;
                stlblPacchetto.Text = mPacchettoSelected.Sigla;
            }
        }
        
        GridPosto postoSelected;
        
        private List<IntervalloGiorni> listaIntervalli;
        private List<Tariffa> listaTariffe;
        private List<Stagionalita> listaStagionalita;
        private List<Periodi> listaPeriodi;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboOperatori.DisplayMember = "nominativo";
            cboOperatori.DataSource = RepositoryCreator.repoAna.GetOperatori();

            cboListino.DisplayMember = "descrizione";
            cboListino.DataSource = RepositoryCreator.repoTariffe.GetListini();

            listaIntervalli = RepositoryCreator.repoTariffe.GetIntervalloGiorni();
            listaStagionalita = RepositoryCreator.repoTariffe.GetStagionalita();


            listaPeriodi = new List<Periodi>();
            foreach (Stagionalita s in listaStagionalita)
            {
                listaPeriodi.AddRange(s.Periodi);
            }

            dtaDal.Value = DateTime.Today;
            dtaDal.ValueChanged += EleboraIntervallo;
            dtaAl.ValueChanged += EleboraIntervallo;
            EleboraIntervallo(null, EventArgs.Empty);

            CostruzionePanelPacchetti();
        }

        #region Pacchetti

        private void CostruzionePanelPacchetti()
        {
            List<Pacchetto> pacchetti = RepositoryCreator.repoPacchetti.GetPacchetti();
            panelPacchetti.ColumnCount = 1;
            panelPacchetti.RowCount = pacchetti.Count+1;

            panelPacchetti.ColumnStyles.Clear();
            for (int i = 0; i < 1; i++)
            {
                panelPacchetti.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            }
            panelPacchetti.RowStyles.Clear();
            for (int i = 0; i < pacchetti.Count; i++)
            {
                panelPacchetti.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            }


            int riga = 0;
            foreach (Pacchetto p in pacchetti)
            {
                Button btn = new Button();
                btn.Text = p.Sigla;
                btn.BackColor = p.Colore;
                btn.Tag = p;
                btn.Click += BtnPacchettoClick;
                panelPacchetti.Controls.Add(btn, 0, riga++);
                btn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top; 
            }

        }

        private void BtnPacchettoClick(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Pacchetto p = btn.Tag as Pacchetto;
            PacchettoSelected = p;
        }

        #endregion

        #region Settori

        private void CostruzioneSettori(List<Settore> listaSettori)
        {
            tabSettori.TabPages.Clear();
            foreach (Settore settore in listaSettori)
            {
                tabSettori.TabPages.Add("settore:" + settore.ID.ToString(), settore.Zona.Descrizione + " - " + settore.Descrizione);
                Panel pannello = new Panel();
                pannello.Name = "pannello:" + settore.ID.ToString();
                tabSettori.TabPages["settore:" + settore.ID.ToString()].Controls.Add(pannello);
                pannello.Dock = DockStyle.Fill;

                pannello.Controls.Clear();

                List<Posto> lposti = RepositoryCreator.repoMappa.GetPosti(settore);
                int dimensione = 30;
                
                pannello.Visible = false;

                Size size = new Size(dimensione, dimensione);

                //int numero = 1;
                foreach (Posto posto in lposti)
                {
                    GridPosto g = new GridPosto();
                    g.ColoreLibero = Color.White;
                    g.ColoreOccupato = Color.Red;

                    g.ActivateItem1(Color.White);
                    g.ActivateItem2(Color.White);
                    g.ActivateItem3(Color.White);
                    
                    //g.Name = "gridposto" + numero++.ToString();
                    g.Location = new Point((posto.Colonna - 1) * dimensione, (posto.Riga - 1) * dimensione);
                    g.Size = size;
                    g.Item4.TextAlign = ContentAlignment.MiddleCenter;
                    g.Posto = posto;
                    
                    g.Item4Clicked += GItem4Clicked;
                    g.Item1Clicked += GItem4Clicked;
                    g.Item2Clicked += GItem4Clicked;
                    g.Item3Clicked += GItem4Clicked;

                    g.Item4MouseMove += GItem4MouseMove;

                    pannello.Controls.Add(g);
                }
                pannello.Visible = true;
            }
        }

        void GItem4MouseMove(object sender, GridPosto.PostoEventArgs e)
        {
            //if (lastSelezionato != null)
            //{
            //    if (!lastSelezionato.Equals(sender as GridPosto))
            //    {
            //        lastSelezionato.Selezionato = false;
            //        lastSelezionato = sender as GridPosto;
            //        lastSelezionato.Selezionato = true;
            //    }
            //}
            //else
            //{
            //    lastSelezionato = sender as GridPosto;
            //    lastSelezionato.Selezionato = true;
            //}

            //stlblPosizione.Text = string.Format("{0} (R{1},C{2})", e.Posto.Posizione.Sigla, e.Posto.Riga.ToString(), e.Posto.Colonna.ToString());
            //stlblImporto.Text = GetTariffa(cboListino.SelectedItem as Listino, (drGiornaliero.DataSource as List<Pacchetto>)[drGiornaliero.CurrentItemIndex], e.Posto.Posizione, dtaDal.Value.Date, dtaAl.Value.Date, new IntervalloGiorni()).ToString();
        }

        void GItem4Clicked(object sender, GridPosto.PostoEventArgs e)
        {
            if (postoSelected != null)
            {
                if (!postoSelected.Equals(sender as GridPosto))
                {
                    postoSelected.Selezionato = false;
                    postoSelected = sender as GridPosto;
                    postoSelected.Selezionato = true;
                }
            }
            else
            {
                postoSelected = sender as GridPosto;
                postoSelected.Selezionato = true;
            }

            if (postoSelected.Posto.PacchettoPredefinito.ID!=0)
                PacchettoSelected = postoSelected.Posto.PacchettoPredefinito;
            
            
            stlblPosizione.Text = string.Format("{0} (R{1},C{2})", e.Posto.Posizione.Sigla, e.Posto.Riga.ToString(), e.Posto.Colonna.ToString());
            stlblImporto.Text = GetTariffa(cboListino.SelectedItem as Listino, PacchettoSelected==null? new Pacchetto(){ ID=0, Sigla=""}: PacchettoSelected, e.Posto.Posizione, dtaDal.Value.Date, dtaAl.Value.Date, new IntervalloGiorni()).ToString();
            //stlblPosizione.Text = string.Format("{0} (R{1},C{2})",e.Posto.Posizione.Sigla,e.Posto.Riga.ToString(), e.Posto.Colonna.ToString());
        }
        
        #endregion

        #region gestione della data
        
        private void BtnGiornoClick(object sender, EventArgs e)
        {
            dtaDal.Value = DateTime.Today.Date;
            numGiorni.Value = 1;
            dtaAl.Value = dtaDal.Value;
        }

        private void NumGiorniValueChanged(object sender, EventArgs e)
        {
            dtaAl.Value = dtaDal.Value.AddDays((double)numGiorni.Value-1);
        }

        #endregion


        private void ElaborazioneVendita()
        {
            Listino listino = cboListino.SelectedItem as Listino;
            Pacchetto pacchetto = (PacchettoSelected == null ? new Pacchetto() { ID = 0, Sigla = "" }: PacchettoSelected);
            Posto posto = postoSelected.Posto;
            Posizione posizione = posto.Posizione;
            IntervalloGiorni intervallo = GetIntervalloFromDate(dtaDal.Value.Date, dtaAl.Value.Date);

            stlblImporto.Text = GetTariffa(listino, pacchetto,  posizione, dtaDal.Value.Date, dtaAl.Value.Date, intervallo).ToString();
        }

        private decimal GetTariffa(Listino listino, Pacchetto pacchetto, Posizione posizione, DateTime dal, DateTime al, IntervalloGiorni intervallo)
        { 
            // ricerca sulle tariffe del listino al cambiamento del listino stesso

            Stagionalita stagionalita=new Stagionalita();

            decimal totale = 0;

            if (intervallo.ID == 0)
                intervallo = GetIntervalloFromDate(dal, al);

            if (dal <= al)
            {
                for (DateTime d = dal; d <= al; d = d.AddDays(1))
                {
                    if (listaPeriodi.Exists(p => p.Dal <= d && p.Al >= d))
                    {
                        stagionalita = listaPeriodi.First(p => p.Dal <= d && p.Al >= d).Stagionalita;
                    }
                    if (listaTariffe.Exists(t => t.Listino.Equals(listino) && t.Pacchetto.Equals(pacchetto) && t.Posizione.Equals(posizione) && t.IntervalloGiorni.Equals(intervallo) && t.Stagionalita.Equals(stagionalita)))
                    {
                        totale += listaTariffe.First(t => t.Listino.Equals(listino) && t.Pacchetto.Equals(pacchetto) && t.Posizione.Equals(posizione) && t.IntervalloGiorni.Equals(intervallo) && t.Stagionalita.Equals(stagionalita)).Importo;
                    }
                }
                // inserire qui la mezza tariffa
            }
            return totale;
        }

        IntervalloGiorni GetIntervalloFromDate(DateTime dal, DateTime al)
        {
            int giorni = al.Subtract(dal).Days + 1;
            IntervalloGiorni intervallo = new IntervalloGiorni();
            if (listaIntervalli.Exists(i => i.Da <= giorni && i.A >= giorni))
            {
                intervallo = listaIntervalli.First(i => i.Da <= giorni && i.A >= giorni);
            }
            return intervallo;
        }

        void EleboraIntervallo(object sender, EventArgs e)
        {
            stlblIntervallo.Text = GetIntervalloFromDate(dtaDal.Value.Date, dtaAl.Value.Date).Descrizione;
        }

        private void DtaDalValueChanged(object sender, EventArgs e)
        {
            dtaAl.MinDate = dtaDal.Value.Date;
            dtaAl.Value = dtaDal.Value;
        }

        private void CboListinoSelectedIndexChanged(object sender, EventArgs e)
        {
            stlblListino.Text = (cboListino.SelectedItem as Listino).Descrizione;
            listaTariffe = RepositoryCreator.repoTariffe.GetTariffe(cboListino.SelectedItem as Listino);
        }

        private void CboPuntoVenditaSelectedIndexChanged(object sender, EventArgs e)
        {
            CostruzioneSettori((cboPuntoVendita.SelectedItem as PuntoVendita).Settori);
        }

        private void CboOperatoriSelectedIndexChanged(object sender, EventArgs e)
        {
            cboPuntoVendita.DisplayMember = "insegna";
            cboPuntoVendita.DataSource = (cboOperatori.SelectedItem as Operatore).PuntiVendita;
        }

        private void panelPacchetti_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
