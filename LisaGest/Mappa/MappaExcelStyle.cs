using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Repository.Anagrafiche;
using Repository.Listini;
using Repository.Mappa;
using Repository.Pacchetti;

namespace DrBeachAdmin.Mappa
{
    public partial class MappaExcelStyle : Form
    {
        private Settore mSettore;
        public Settore Settore
        {
            get
            {
                return mSettore;
            }
            set
            {
                mSettore = value;
                CaricoDatiSettore();
            }
        }

        public MappaExcelStyle()
        {
            InitializeComponent();
        }

        private void MappaExcelStyle_Load(object sender, EventArgs e)
        {
            lblNomeSettore.Text = Settore.Zona.Descrizione + " - " + Settore.Descrizione;

            
            cboPosizioni.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetPosizioni();
            cboPosizioni.DisplayMember = "Descrizione";
            cboPosizioni.ValueMember = "ID";

            cboPacchetti.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetPacchetti();
            cboPacchetti.DisplayMember = "Descrizione";
            cboPacchetti.ValueMember = "ID";

            cboBagnini.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetBagnini();
            cboBagnini.DisplayMember = "Nominativo";
            cboBagnini.ValueMember = "ID";

        }

        private void EliminaPostiSelezionati()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<Posto> posti = new List<Posto>();
            foreach (DataGridViewRow riga in Griglia.SelectedRows)
            {
                if (riga.Cells["insegna"].Tag != null)
                {
                    posti.Add(riga.Cells["insegna"].Tag as Posto);
                    Griglia.Rows.Remove(riga);
                }
            }
            foreach (DataGridViewRow riga in Griglia.SelectedRows)
            {
                Griglia.Rows.Remove(riga);
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Delete(posti);
        }

        private void ApplicaPosizioneSelezionata(string posizione)
        {
            foreach (DataGridViewCell cella in Griglia.SelectedCells)
            {
                    cella.Value = posizione;
            }
        }

        private void ApplicaPacchettoPredefinito(string pacchetto)
        {
            foreach (DataGridViewCell cella in Griglia.SelectedCells)
            {
                cella.Value = pacchetto;
            }
        }

        private void ApplicaBagninoSelezionato(string bagnino)
        {
            foreach (DataGridViewCell cella in Griglia.SelectedCells)
            {
                cella.Value = bagnino;
            }
        }


        private void CreazioneGriglia()
        {
            Griglia.Columns.Clear();
            Griglia.Rows.Clear();

            Griglia.AllowUserToAddRows = false;
            Griglia.AllowUserToDeleteRows = false;

            //composizione delle colonne
            Griglia.Columns.Add("prg", "Prg");
            Griglia.Columns.Add("insegna", "Insegna");
            Griglia.Columns.Add("insegna2", "Insegna2");
            Griglia.Columns.Add("fila", "Fila");
            Griglia.Columns.Add("colonna", "Colonna");
            Griglia.Columns.Add("posizione", "Posizione");
            Griglia.Columns.Add("pacchetto", "Pacchetto");
            Griglia.Columns.Add("bagnino", "Bagnino");
            Griglia.Columns.Add("cx", "Cx");
            Griglia.Columns.Add("cy", "Cy");
            Griglia.Columns.Add("dw", "Larghezza");
            Griglia.Columns.Add("dh", "Altezza");

            Griglia.Columns["cx"].ValueType= typeof(float);
            Griglia.Columns["cy"].ValueType = typeof(float);
            Griglia.Columns["dw"].ValueType = typeof(float);
            Griglia.Columns["dh"].ValueType = typeof(float);

            Griglia.Columns["colonna"].ValueType = typeof(int);
            Griglia.Columns["fila"].ValueType = typeof(int);


            //composizione delle righe
            for (int i = 0; i < 1000; i++)
            {
                Griglia.Rows.Add(Settore.Righe);
            }

            // definizione della colonna delle file
            Griglia.Columns[0].Frozen = true;
            Griglia.Columns[0].ReadOnly = true;
            Griglia.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;


        }

        private void CaricoDatiSettore()
        {
            CreazioneGriglia();

            List<Posto> lp = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetPosti(Settore).OrderBy(y => y.Colonna).OrderBy(x => x.Riga).ToList();

            int riga = 0;
            foreach (Posto p in lp)
            {
                Griglia.Rows[riga].Cells["prg"].Value = riga+1;
                Griglia.Rows[riga].Cells["insegna"].Value = p.Insegna;
                Griglia.Rows[riga].Cells["insegna2"].Value = p.Insegna2;
                Griglia.Rows[riga].Cells["fila"].Value = p.Riga;
                Griglia.Rows[riga].Cells["colonna"].Value = p.Colonna;
                Griglia.Rows[riga].Cells["posizione"].Value = p.Posizione.Sigla;
                Griglia.Rows[riga].Cells["pacchetto"].Value = p.PacchettoPredefinito.Sigla;
                Griglia.Rows[riga].Cells["bagnino"].Value = p.BagninoPredefinito.Nominativo;
                Griglia.Rows[riga].Cells["cx"].Value = p.Origine.X;
                Griglia.Rows[riga].Cells["cy"].Value = p.Origine.Y;
                Griglia.Rows[riga].Cells["dw"].Value = p.Dimensioni.Width;
                Griglia.Rows[riga].Cells["dh"].Value = p.Dimensioni.Height;

                Griglia.Rows[riga].Cells["insegna"].Tag = p;
                riga++;
            }
        }

        private void BtnApplicaPacchettiPredefinitiClick(object sender, EventArgs e)
        {
            ApplicaPacchettoPredefinito((cboPacchetti.SelectedItem as Pacchetto).Sigla);
        }

        private void BtnApplicaPosizioniClick(object sender, EventArgs e)
        {
            ApplicaPosizioneSelezionata((cboPosizioni.SelectedItem as Posizione).Sigla);
        }

        private void Button1Click(object sender, EventArgs e)
        {
            EliminaPostiSelezionati();
        }

        private void SalvaPosti()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<Posto> posti = new List<Posto>();

            posti.Clear();
            foreach (DataGridViewRow riga in Griglia.Rows)
            {
                var cella = riga.Cells["insegna"];
                if (cella.Value != null && cella.Value.ToString() != string.Empty)
                {
                    if (cella.Tag == null)
                        posti.Add(FromRowToPosto(riga));
                    else // SE IL POSTO E' STATO MODIFICATO
                    {
                        Posto prow = FromRowToPosto(riga);
                        Posto p = cella.Tag as Posto;
                        prow.ID = p.ID;
                        posti.Add(prow);
                    }
                }
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(posti);
        }

        private Posto FromRowToPosto(DataGridViewRow riga)
        {
            List<Posizione> posizioni = cboPosizioni.DataSource as List<Posizione>;
            List<Pacchetto> pacchetti = cboPacchetti.DataSource as List<Pacchetto>;
            List<Bagnino> bagnini = cboBagnini.DataSource as List<Bagnino>;

            Posto p = new Posto();
            p.Visibile = true;
            p.Colonna = (int)riga.Cells["colonna"].Value;
            p.Riga = (int)riga.Cells["fila"].Value;
            p.Insegna = riga.Cells["insegna"].Value.ToString();
            p.Insegna2 = riga.Cells["insegna2"].Value.ToString();
            p.Settore = Settore;

            if (bagnini.Exists(pos => pos.Nominativo == (riga.Cells["bagnino"].Value == null ? "" : riga.Cells["bagnino"].Value.ToString())))
                p.BagninoPredefinito = bagnini.Single(pos => pos.Nominativo == (riga.Cells["bagnino"].Value == null ? "" : riga.Cells["bagnino"].Value.ToString()));
            else
                p.BagninoPredefinito = new Bagnino() { ID = 0 };


            if (posizioni.Exists(pos => pos.Sigla == (riga.Cells["posizione"].Value == null ? "" : riga.Cells["posizione"].Value.ToString())))
                p.Posizione = posizioni.Single(pos => pos.Sigla == (riga.Cells["posizione"].Value == null ? "" : riga.Cells["posizione"].Value.ToString()));
            else
                p.Posizione = new Posizione() { ID = 1 };
            
            if (pacchetti.Exists(pac => pac.Sigla == (riga.Cells["pacchetto"].Value == null ? "" : riga.Cells["pacchetto"].Value.ToString())))
                p.PacchettoPredefinito = pacchetti.Single(pac => pac.Sigla == (riga.Cells["pacchetto"].Value == null ? "" : riga.Cells["pacchetto"].Value.ToString()));

            float cx = (riga.Cells["cx"].Value == null ? 0 : (float)riga.Cells["cx"].Value);
            float cy = (riga.Cells["cy"].Value == null ? 0 : (float)riga.Cells["cy"].Value); 
            float dw = (riga.Cells["dw"].Value == null ? 0 : (float)riga.Cells["dw"].Value); 
            float dh = (riga.Cells["dh"].Value == null ? 0 : (float)riga.Cells["dh"].Value);

            p.Origine = new PointF(cx, cy);
            p.Dimensioni = new SizeF(dw,dh);

            return p;
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            SalvaPosti();
            CaricoDatiSettore();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Griglia.CopyToClip();
        }

        private void pasteCtrlVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Griglia.PasteFromClipboard();
        }

        private void BtnPasserelleOrizzontaleClick(object sender, EventArgs e)
        {
            int fila = 0;
            string sfila = Microsoft.VisualBasic.Interaction.InputBox("Inserire la fila prima della passerella.", "Passerella orizzontale");

            
            string spixel = Microsoft.VisualBasic.Interaction.InputBox("Inserire la dimensione della passarella.", "Passerella orizzontale");
            
            
            if (int.TryParse(sfila, out fila))
            {
                
                List<Posto> lista = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetPosti(Settore);
                List<Posto> daspostare = lista.Where(x => x.Riga > fila).ToList();
                daspostare.ForEach(y => y.Origine = new PointF(y.Origine.X, y.Origine.Y + Convert.ToInt32(spixel)));
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(daspostare);
            }
            CaricoDatiSettore();
        }

        private void BtnPasserellaVerticaleClick(object sender, EventArgs e)
        {
            int fila = 0;
            string sfila = Microsoft.VisualBasic.Interaction.InputBox("Inserire l'impianto prima della passerella.", "Passerella verticale");
            
            string spixel = Microsoft.VisualBasic.Interaction.InputBox("Inserire la dimensione della passarella.", "Passerella verticale");

            if (int.TryParse(sfila, out fila))
            {
                List<Posto> lista = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetPosti(Settore);
                List<Posto> daspostare = lista.Where(x => x.Colonna > fila).ToList();
                daspostare.ForEach(y => y.Origine = new PointF(y.Origine.X + Convert.ToInt32(spixel), y.Origine.Y));
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(daspostare);
            }
            CaricoDatiSettore();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int fila = 0;
            string sfila = Microsoft.VisualBasic.Interaction.InputBox("Inserire l'impianto prima della passerella.", " - Passerella verticale");


            string spixel = Microsoft.VisualBasic.Interaction.InputBox("Inserire la dimensione della passarella.", "Passerella verticale");

            if (int.TryParse(sfila, out fila))
            {
                List<Posto> lista = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetPosti(Settore);
                List<Posto> daspostare = lista.Where(x => x.Colonna > fila).ToList();
                daspostare.ForEach(y => y.Origine = new PointF(y.Origine.X - Convert.ToInt32(spixel), y.Origine.Y));
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(daspostare);
            }
            CaricoDatiSettore();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int fila = 0;
            string sfila = Microsoft.VisualBasic.Interaction.InputBox("Inserire la fila prima della passerella.", "- Passerella orizzontale");

            string spixel = Microsoft.VisualBasic.Interaction.InputBox("Inserire la dimensione della passarella.", "Passerella orizzontale");
            
            if (int.TryParse(sfila, out fila))
            {
                List<Posto> lista = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetPosti(Settore);
                List<Posto> daspostare = lista.Where(x => x.Riga > fila).ToList();
                daspostare.ForEach(y => y.Origine = new PointF(y.Origine.X, y.Origine.Y - Convert.ToInt32(spixel)));
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(daspostare);
            }
            CaricoDatiSettore();
        }

        private void btnMisurePosti_Click(object sender, EventArgs e)
        {
            string larghezza = Microsoft.VisualBasic.Interaction.InputBox("Inserire la larghezza del posto.", "Imposta dimensioni");
            string altezza = Microsoft.VisualBasic.Interaction.InputBox("Inserire l'altezza del posto.", "Imposta dimensioni");

            List<Posto> lista = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetPosti(Settore);

            lista.ForEach(y => 
            { 
                y.Dimensioni= new SizeF(Convert.ToSingle(larghezza),Convert.ToSingle(altezza));
                y.Origine = new PointF(y.Colonna * y.Dimensioni.Width, y.Riga * y.Dimensioni.Height);
            });

            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(lista);
            CaricoDatiSettore();
        }

        private void Griglia_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnApplicaBagnino_Click(object sender, EventArgs e)
        {
            ApplicaBagninoSelezionato((cboBagnini.SelectedItem as Bagnino).Nominativo);
        }
    }
}
