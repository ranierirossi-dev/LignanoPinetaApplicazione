using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Repository.Mappa;

namespace DrBeachAdmin.Mappa
{
    public partial class ElementiGraficiExcelStyle : Form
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

        public ElementiGraficiExcelStyle()
        {
            InitializeComponent();
        }

        private void ElementiGraficiExcelStyle_Load(object sender, EventArgs e)
        {

        }

        private void CreazioneGriglia()
        {
            Griglia.Columns.Clear();
            Griglia.Rows.Clear();

            Griglia.AllowUserToAddRows = false;
            Griglia.AllowUserToDeleteRows = false;

            //composizione delle colonne
            Griglia.Columns.Add("prg", "Prg");
            Griglia.Columns.Add("tipo", "Tipo");
            Griglia.Columns.Add("insegna", "Insegna");
            Griglia.Columns.Add("cx", "Cx");
            Griglia.Columns.Add("cy", "Cy");
            Griglia.Columns.Add("dw", "Larghezza");
            Griglia.Columns.Add("dh", "Altezza");
            Griglia.Columns.Add("imagefile", "ImageFile");

            Griglia.Columns["cx"].ValueType = typeof(float);
            Griglia.Columns["cy"].ValueType = typeof(float);
            Griglia.Columns["dw"].ValueType = typeof(float);
            Griglia.Columns["dh"].ValueType = typeof(float);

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

            List<ElementoGrafico> lp = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetElementiGrafici(Settore).OrderBy(y => y.Insegna).OrderBy(x => x.TipoElemento).ToList();

            int riga = 0;
            foreach (ElementoGrafico p in lp)
            {
                Griglia.Rows[riga].Cells["prg"].Value = riga + 1;
                Griglia.Rows[riga].Cells["tipo"].Value = p.TipoElemento;
                Griglia.Rows[riga].Cells["insegna"].Value = p.Insegna;
                Griglia.Rows[riga].Cells["cx"].Value = p.Origine.X;
                Griglia.Rows[riga].Cells["cy"].Value = p.Origine.Y;
                Griglia.Rows[riga].Cells["dw"].Value = p.Dimensioni.Width;
                Griglia.Rows[riga].Cells["dh"].Value = p.Dimensioni.Height;
                Griglia.Rows[riga].Cells["imagefile"].Value = p.ImageFile;
                
                Griglia.Rows[riga].Cells["insegna"].Tag = p;
                riga++;
            }
        }

        private void SalvaElementiGrafici()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<ElementoGrafico> posti = new List<ElementoGrafico>();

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
                        ElementoGrafico prow = FromRowToPosto(riga);
                        ElementoGrafico p = cella.Tag as ElementoGrafico;
                        prow.ID = p.ID;
                        posti.Add(prow);
                    }
                }
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(posti);
        }

        private ElementoGrafico FromRowToPosto(DataGridViewRow riga)
        {
            ElementoGrafico p = new ElementoGrafico();
            p.TipoElemento = riga.Cells["tipo"].Value.ToString();
            p.Insegna = riga.Cells["insegna"].Value.ToString();
            p.Settore = Settore;

            float cx = (riga.Cells["cx"].Value == null ? 0 : (float)riga.Cells["cx"].Value);
            float cy = (riga.Cells["cy"].Value == null ? 0 : (float)riga.Cells["cy"].Value);
            float dw = (riga.Cells["dw"].Value == null ? 0 : (float)riga.Cells["dw"].Value);
            float dh = (riga.Cells["dh"].Value == null ? 0 : (float)riga.Cells["dh"].Value);

            p.Origine = new PointF(cx, cy);
            p.Dimensioni = new SizeF(dw, dh);

            p.ImageFile = (riga.Cells["imagefile"].Value == null ? "" : (string)riga.Cells["imagefile"].Value);

            return p;
        }

        private void CopyToolStripMenuItemClick(object sender, EventArgs e)
        {
            Griglia.CopyToClip();
        }

        private void PasteCtrlVToolStripMenuItemClick(object sender, EventArgs e)
        {
            Griglia.PasteFromClipboard();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SalvaElementiGrafici();
            CaricoDatiSettore();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EliminaElementiGrafici();
        }

        private void EliminaElementiGrafici()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<ElementoGrafico> elementi = new List<ElementoGrafico>();
            foreach (DataGridViewRow riga in Griglia.SelectedRows)
            {
                if (riga.Cells["insegna"].Tag != null)
                {
                    elementi.Add(riga.Cells["insegna"].Tag as ElementoGrafico);
                }
            }
            foreach (DataGridViewRow riga in Griglia.SelectedRows)
            {
                Griglia.Rows.Remove(riga);
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Delete(elementi);
        }

        private void btnPasserelleOrizzontale_Click(object sender, EventArgs e)
        {
            int fila = 0;
            string sfila = Microsoft.VisualBasic.Interaction.InputBox("Inserire la coordinata prima dell'elemento.", "Spostamento verticale");
            string spixel = Microsoft.VisualBasic.Interaction.InputBox("Inserire la dimensione dello spostamento.", "Spostamento verticale");

            if (int.TryParse(sfila, out fila))
            {
                List<ElementoGrafico> lp = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetElementiGrafici(Settore).OrderBy(y => y.Insegna).OrderBy(x => x.TipoElemento).ToList();
                List<ElementoGrafico> daspostare = lp.Where(x => x.Origine.Y >= fila).ToList();
                daspostare.ForEach(y => y.Origine = new PointF(y.Origine.X, y.Origine.Y + Convert.ToInt32(spixel)));
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(daspostare);
            }
            CaricoDatiSettore();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int fila = 0;
            string sfila = Microsoft.VisualBasic.Interaction.InputBox("Inserire la coordinata prima dell'elemento.", "Spostamento");
            string spixel = Microsoft.VisualBasic.Interaction.InputBox("Inserire la dimensione dello spostamento.", "Spostamento");

            if (int.TryParse(sfila, out fila))
            {
                List<ElementoGrafico> lp = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetElementiGrafici(Settore).OrderBy(y => y.Insegna).OrderBy(x => x.TipoElemento).ToList();
                List<ElementoGrafico> daspostare = lp.Where(x => x.Origine.Y >= fila).ToList();
                daspostare.ForEach(y => y.Origine = new PointF(y.Origine.X, y.Origine.Y - Convert.ToInt32(spixel)));
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(daspostare);
            }
            CaricoDatiSettore();

        }

        private void btnPasserellaVerticale_Click(object sender, EventArgs e)
        {
            int fila = 0;
            string sfila = Microsoft.VisualBasic.Interaction.InputBox("Inserire la coordinata prima dell'elemento.", "Spostamento");
            string spixel = Microsoft.VisualBasic.Interaction.InputBox("Inserire la dimensione dello spostamento.", "Spostamento");

            if (int.TryParse(sfila, out fila))
            {
                List<ElementoGrafico> lp = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetElementiGrafici(Settore).OrderBy(y => y.Insegna).OrderBy(x => x.TipoElemento).ToList();
                List<ElementoGrafico> daspostare = lp.Where(x => x.Origine.X >= fila).ToList();
                daspostare.ForEach(y => y.Origine = new PointF(y.Origine.X + Convert.ToInt32(spixel), y.Origine.Y));
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(daspostare);
            }
            CaricoDatiSettore();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int fila = 0;
            string sfila = Microsoft.VisualBasic.Interaction.InputBox("Inserire la coordinata prima dell'elemento.", "Spostamento");
            string spixel = Microsoft.VisualBasic.Interaction.InputBox("Inserire la dimensione dello spostamento.", "Spostamento");

            if (int.TryParse(sfila, out fila))
            {
                List<ElementoGrafico> lp = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetElementiGrafici(Settore).OrderBy(y => y.Insegna).OrderBy(x => x.TipoElemento).ToList();
                List<ElementoGrafico> daspostare = lp.Where(x => x.Origine.X >= fila).ToList();
                daspostare.ForEach(y => y.Origine = new PointF(y.Origine.X - Convert.ToInt32(spixel), y.Origine.Y));
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(daspostare);
            }
            CaricoDatiSettore();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int numero = 0;
            string snumero = Microsoft.VisualBasic.Interaction.InputBox("Quanti impianti devo creare?.", "Creazione riga impianti");
            string larghezza = Microsoft.VisualBasic.Interaction.InputBox("Larghezza singolo rettangolo.", "Creazione riga impianti");
            string altezza = Microsoft.VisualBasic.Interaction.InputBox("Altezza singolo rettangolo.", "Creazione riga impianti");

            if (larghezza == "" || altezza == "" || snumero == "") return;
            
            if (int.TryParse(snumero, out numero))
            {
                List<ElementoGrafico> lp = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetElementiGrafici(Settore).Where(y => y.TipoElemento.ToLower()=="impianti").ToList();
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Delete(lp);
                for (int i = 0; i < numero; i++)
                {
                    ElementoGrafico eg = new ElementoGrafico() { Dimensioni = new SizeF(Convert.ToSingle(larghezza), Convert.ToSingle(altezza)), Insegna = (i+1).ToString("00"), Origine = new PointF((i+1) * Convert.ToSingle(larghezza),0), Settore= Settore, TipoElemento="impianti"  };
                    Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(eg);
                }
            }
            CaricoDatiSettore();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            int numero = 0;
            string snumero = Microsoft.VisualBasic.Interaction.InputBox("Quante righe devo creare?.", "Creazione colonna righe");
            string larghezza = Microsoft.VisualBasic.Interaction.InputBox("Larghezza singolo rettangolo.", "Creazione colonna righe");
            string altezza = Microsoft.VisualBasic.Interaction.InputBox("Altezza singolo rettangolo.", "Creazione colonna righe");

            if (larghezza == "" || altezza == "" || snumero == "") return;

            if (int.TryParse(snumero, out numero))
            {
                List<ElementoGrafico> lp = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetElementiGrafici(Settore).Where(y => y.TipoElemento.ToLower() == "file").ToList();
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Delete(lp);
                for (int i = 0; i < numero; i++)
                {
                    ElementoGrafico eg = new ElementoGrafico() { Dimensioni = new SizeF(Convert.ToSingle(larghezza), Convert.ToSingle(altezza)), Insegna = (i + 1).ToString("00"), Origine = new PointF(0, (i+1) * Convert.ToSingle(altezza)), Settore = Settore, TipoElemento = "file" };
                    Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(eg);
                }
            }
            CaricoDatiSettore();
        }


    }
}
