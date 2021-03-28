using Repository.Anagrafiche;
using Repository.Mappa;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cassa.FormsProgramma
{
    public partial class Statistiche : Form
    {
        int dispSettore = 0;
        int dispZona = 0;
        List<RigaStatistica> lDati = new List<RigaStatistica>();

        List<Color> listaColori = new List<Color>();


        class RigaStatistica
        {
            public DateTime Data { get; set; }
            public string Sigla { get; set; }
            public int Riga { get; set; }
            public int Colonna { get; set; }
            public int IDConvenzione { get; set; }
        }





        private Point saveOrigine = new Point(0, 0);
        private int saveImpianto = 0;
        private int saveImpiantoFinale = 1000;

        public Statistiche()
        {
            InitializeComponent();
        }

        private void Statistiche_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.ombrellone;
            timer1.Enabled = true;
            dtaDal.Value = DateTime.Today.Date;
            CostruzioneSettori(Program.PuntoVenditaSelezionato.Settori);

            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder(Program.configFile.ConnectionString);
            this.Text = string.Format("Spiaggia - {0}, Database {1}, Listino {2}", Stampa.StampaBolletta.TraduciUfficio(Program.PuntoVenditaSelezionato.Insegna), sb.InitialCatalog, Program.configFile.Listino);

            //listaColori.Add(Color.FromArgb(10, Color.Green));
            //listaColori.Add(Color.FromArgb(20, Color.Green));
            //listaColori.Add(Color.FromArgb(30, Color.Green));
            //listaColori.Add(Color.FromArgb(50, Color.Green));
            //listaColori.Add(Color.FromArgb(70, Color.Green));
            //listaColori.Add(Color.FromArgb(90, Color.Green));
            //listaColori.Add(Color.FromArgb(110, Color.Green));
            //listaColori.Add(Color.FromArgb(130, Color.Green));
            //listaColori.Add(Color.FromArgb(150, Color.Green));
            //listaColori.Add(Color.FromArgb(170, Color.Green));
            listaColori.Add(Color.LightSkyBlue);
            listaColori.Add(Color.LightSkyBlue);
            listaColori.Add(Color.LightSkyBlue);
            listaColori.Add(Color.SkyBlue);
            listaColori.Add(Color.SkyBlue);
            listaColori.Add(Color.SkyBlue);
            listaColori.Add(Color.SkyBlue);
            listaColori.Add(Color.DeepSkyBlue);
            listaColori.Add(Color.DeepSkyBlue);
            listaColori.Add(Color.DeepSkyBlue);

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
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


        private bool TestValiditaDatoStatistico(RigaStatistica r)
        {
            bool tipo = false;
            bool cosa = false;

            if (r.IDConvenzione != 1 && chkConvenzioni.Checked) tipo = true;  
            if (r.IDConvenzione == 1 && chkPrivati.Checked) tipo=true;

            if (r.Sigla.ToLower() == chkGaz.Text.ToLower() && chkGaz.Checked) cosa = true;
            if (r.Sigla.ToLower() == chkOza.Text.ToLower() && chkOza.Checked) cosa = true;
            if (r.Sigla.ToLower() == chkOll.Text.ToLower() && chkOll.Checked) cosa = true;
            if (r.Sigla.ToLower() == chkOls.Text.ToLower() && chkOls.Checked) cosa = true;
            if (r.Sigla.ToLower() == chkOss.Text.ToLower() && chkOss.Checked) cosa = true;
            if (r.Sigla.ToLower() == chkCab.Text.ToLower() && chkCab.Checked) cosa = true;

            return tipo & cosa;
            
        }


        private void DisegnaSingoloSettore(Settore settore)
        {
            // RECUPERO DEI DATI OCCUPAZIONE DEL SETTORE
            GetDatiStatistici(out dispSettore, out dispZona, out lDati);


            Program.SettoreAttivo = settore;

            Panel pannello = tabSettori.TabPages["settore:" + settore.ID.ToString()].Controls["pannello:" + settore.ID.ToString()] as Panel;
            pannello.Controls.Clear();

            List<Posto> lposti = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetPosti(settore);
            List<ElementoGrafico> lgrafica = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetElementiGrafici(settore);
            List<AbbinamentoPostoConvenzione> labbinamenti = Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetAbbinamentiSettore(settore);


            gridStatistica g = new gridStatistica
            {
                Name = "picture" + settore.ID.ToString()
            };


            #region STATISTICA

            List<PostoPerStatistica> lstat = new List<PostoPerStatistica>();
            foreach (Posto item in lposti)
            {
                lstat.Add(item.ClonePerStatistica());
            }

            int giorni = (dtaAl.Value.Date.Subtract(dtaDal.Value.Date).Days + 1);
            // DATI I POSTI PER STATISTICA, LI AGGIORNO CON IL VALORE OPPORTUNO DALLA LISTA
            if (lDati.Count > 0)
            {
                foreach (PostoPerStatistica item in lstat)
                {
                    item.BackColor = Color.White;
                    if (radioNumeri.Checked)
                    {
                        item.Valore = lDati.Count(x => x.Riga == item.Riga && x.Colonna == item.Colonna && TestValiditaDatoStatistico(x));
                        if (item.Valore == 0) item.BackColor = Color.Orange;
                        if (item.Valore == giorni) item.BackColor = Color.LightGreen;
                    }

                    if (radioPercentuale.Checked)
                    {
                        item.Valore = (lDati.Count(x => x.Riga == item.Riga && x.Colonna == item.Colonna && TestValiditaDatoStatistico(x))*100)/giorni;
                        if (item.Valore == 0) item.BackColor = Color.Orange;
                        if (item.Valore == 100) item.BackColor = Color.LightGreen;
                    }

                    decimal percento = (lDati.Count(x => x.Riga == item.Riga && x.Colonna == item.Colonna && TestValiditaDatoStatistico(x)) * 100) / giorni;
                    if (percento > 0 && percento < 100)
                        item.BackColor = listaColori[(int)percento / 10];

                }
            }
            int totOccupazioneSettore = lDati.Count();
            int totDispoSettore = dispSettore * giorni;
            int totDispoZona = dispZona * giorni;
            lblInfo.Text = string.Format("Occupazione intero settore: {0}%, incidenza settore su ufficio: {1}", (totOccupazioneSettore * 100 / (decimal)totDispoSettore).ToString("n2"), (totOccupazioneSettore * 100 / (decimal)totDispoZona).ToString("n2"));


            // AGGIORNAMENTO DELLA LBLINFO 

            #endregion

            g.ListaPosti = lstat;
            g.ElementiGrafici = lgrafica;
            g.AbbinamentiPostoConvenzione = labbinamenti;
            g.TipoInformazione = "occupazione";// tipo mappa

            g.OrigineDisegnoPosti = new Point(0, 0);
            g.DataDaVisualizzare = DateTime.Now.Date;

            g.DrawListaPosti(saveImpianto, saveImpiantoFinale);
            g.DrawAbbinamenti();
            //g.Location = saveOrigine;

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

            g.Size = new Size(Math.Max(wmax, wmax1), Math.Max(hmax, hmax1));

            pannello.Controls.Add(g);

            //g.MouseClick += GMouseClick;
            g.MouseMove += GMouseMove;
        }

        void GMouseMove(object sender, gridStatistica.PostoEventArgs e)
        {
            lblPostoX.Text = string.Format("Posto: {0}, {1} ({2},{3})", e.Posto.Settore.DescrizioneCompleta, e.Posto.Insegna, e.Posto.Riga.ToString(), e.Posto.Colonna.ToString());
        }

        private void BtnRight_Click(object sender, EventArgs e)
        {
            Settore s = (tabSettori.SelectedTab.Tag as Settore);
            Panel pannello = tabSettori.TabPages["settore:" + s.ID.ToString()].Controls["pannello:" + s.ID.ToString()] as Panel;
            gridStatistica griglia = pannello.Controls["picture" + s.ID.ToString()] as gridStatistica;

            if (saveImpianto + 15 < s.Colonne)
                saveImpianto += 15;

            DisegnaSingoloSettore(s);

        }

        private void BtnLeft_Click(object sender, EventArgs e)
        {

            Settore s = (tabSettori.SelectedTab.Tag as Settore);
            Panel pannello = tabSettori.TabPages["settore:" + s.ID.ToString()].Controls["pannello:" + s.ID.ToString()] as Panel;
            gridStatistica griglia = pannello.Controls["picture" + s.ID.ToString()] as gridStatistica;

            if (saveImpianto - 15 >= 0)
                saveImpianto -= 15;

            DisegnaSingoloSettore(s);

        }

        private void btnAlto_Click(object sender, EventArgs e)
        {
            Settore s = (tabSettori.SelectedTab.Tag as Settore);
            Panel pannello = tabSettori.TabPages["settore:" + s.ID.ToString()].Controls["pannello:" + s.ID.ToString()] as Panel;
            gridStatistica griglia = pannello.Controls["picture" + s.ID.ToString()] as gridStatistica;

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
            gridStatistica griglia = pannello.Controls["picture" + s.ID.ToString()] as gridStatistica;

            int proxY = griglia.Top - (pannello.ClientSize.Height / 6);

            if (proxY < (pannello.ClientSize.Height - griglia.Height))
                griglia.Top = pannello.ClientSize.Height - griglia.Height;
            else
                griglia.Top = proxY;

            saveOrigine = griglia.Location;

        }

        #endregion

        private void lblVenditaX_Click(object sender, EventArgs e)
        {

        }

        private void btnOggi_Click(object sender, EventArgs e)
        {

        }

        private void dtaDal_ValueChanged(object sender, EventArgs e)
        {
            dtaAl.MinDate = dtaDal.Value.Date;
            lblGiorni.Text = (dtaAl.Value.Date.Subtract(dtaDal.Value.Date).Days + 1).ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void GetDatiStatistici(out int dispSettore, out int dispZona, out List<RigaStatistica> listaDati)
        {
            Settore s = (tabSettori.SelectedTab.Tag as Settore);
            DataSet d = Program.ClassePerOccupazione.GetDatiStatisticiSettore(s, dtaDal.Value.Date, dtaAl.Value.Date);
            if (d.Tables.Count == 2)
            {
                DataTable tnumeri = d.Tables[0];
                DataTable tdati = d.Tables[1];
                dispSettore = (int)tnumeri.Rows[0]["DISPONIBILI_SETTORE"];
                dispZona = (int)tnumeri.Rows[0]["DISPONIBILI_ZONA"];

                List<RigaStatistica> lista = new List<RigaStatistica>();
                foreach (DataRow r in tdati.Rows)
                {
                    RigaStatistica riga = new RigaStatistica();
                    riga.Data = r["DATA"].ValoreCampo<DateTime>();
                    riga.Sigla = r["sigla"].ValoreCampo<string>();
                    riga.Colonna = r["colonna"].ValoreCampo<int>();
                    riga.Riga = r["riga"].ValoreCampo<int>();
                    riga.IDConvenzione = r["idconvenzione"].ValoreCampo<int>();
                    lista.Add(riga);
                }
                listaDati = lista;
            }
            else
            {
                dispSettore = 0;
                dispZona = 0;
                listaDati = new List<RigaStatistica>();
            }
        }

        private void dtaAl_ValueChanged(object sender, EventArgs e)
        {
            lblGiorni.Text = (dtaAl.Value.Date.Subtract(dtaDal.Value.Date).Days + 1).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Settore s = (tabSettori.SelectedTab.Tag as Settore);
            DisegnaSingoloSettore(s);
        }
    }
}
