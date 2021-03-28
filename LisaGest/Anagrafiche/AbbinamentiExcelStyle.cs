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
using Repository.Mappa;

namespace DrBeachAdmin.Anagrafiche
{
    public partial class AbbinamentiExcelStyle : Form
    {

        private Convenzione mConvenzione;
        public Convenzione Convenzione
        { 
            get
            {
                return mConvenzione;
            }
            set
            {
                mConvenzione = value;
                lblNomeSettore.Text = Convenzione.Insegna;
            }
        }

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

        public AbbinamentiExcelStyle()
        {
            InitializeComponent();
        }

        private void AbbinamentiExcelStyle_Load(object sender, EventArgs e)
        {
            cboSettori.DisplayMember = "DescrizioneCompleta";
            cboSettori.ValueMember = "ID";
            cboSettori.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetSettori();
        }

        private void CreazioneGriglia()
        {
            Griglia.Columns.Clear();
            Griglia.Rows.Clear();

            //Griglia.AllowUserToAddRows = false;
            Griglia.AllowUserToDeleteRows = false;

            //composizione delle colonne
            Griglia.Columns.Add("prg", "Prg");
            Griglia.Columns.Add("fila", "Fila");
            Griglia.Columns.Add("colonna", "Colonna");
            Griglia.Columns.Add("dal", "Dal");
            Griglia.Columns.Add("al", "Al");

            Griglia.Columns["dal"].ValueType = typeof(DateTime);
            Griglia.Columns["al"].ValueType = typeof(DateTime);
            Griglia.Columns["fila"].ValueType = typeof(int);
            Griglia.Columns["colonna"].ValueType = typeof(int);

            // definizione della colonna delle file
            Griglia.Columns[0].Frozen = true;
            Griglia.Columns[0].ReadOnly = true;
            Griglia.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void CaricoDatiSettore()
        {
            CreazioneGriglia();

            List<AbbinamentoPostoConvenzione> lp = Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetAbbinamentiConvenzione(Convenzione).OrderBy(y => y.Dal).OrderBy(x => x.Posto.Colonna).OrderBy(x => x.Posto.Riga).ToList();

            // int riga = 0;
            Griglia.Rows.Clear();
            foreach (AbbinamentoPostoConvenzione p in lp.Where(x=> x.Posto.Settore.Equals(Settore)))
            {
                var indice=Griglia.Rows.Add();
                Griglia.Rows[indice].Cells["prg"].Value = indice + 1;
                Griglia.Rows[indice].Cells["fila"].Value = p.Posto.Riga ;
                Griglia.Rows[indice].Cells["colonna"].Value = p.Posto.Colonna;
                Griglia.Rows[indice].Cells["dal"].Value = p.Dal;
                Griglia.Rows[indice].Cells["al"].Value = p.Al;
                Griglia.Rows[indice].Cells["fila"].Tag = p;
                //riga++;
            }
        }

        private void SalvaAbbinamenti()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<AbbinamentoPostoConvenzione> abbinamenti = new List<AbbinamentoPostoConvenzione>();

            abbinamenti.Clear();
            foreach (DataGridViewRow riga in Griglia.Rows)
            {
                var cella = riga.Cells["fila"];
                if (cella.Value != null && cella.Value.ToString() != string.Empty)
                {
                    if (cella.Tag == null)
                        abbinamenti.Add(FromRowToAbbinamento(riga));
                    else // SE IL POSTO E' STATO MODIFICATO
                    {
                        AbbinamentoPostoConvenzione prow = FromRowToAbbinamento(riga);
                        AbbinamentoPostoConvenzione p = cella.Tag as AbbinamentoPostoConvenzione;
                        prow.ID = p.ID;
                        abbinamenti.Add(prow);
                    }
                }
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoAna.Save(abbinamenti);
        }

        private AbbinamentoPostoConvenzione FromRowToAbbinamento(DataGridViewRow riga)
        {
            try
            {
                AbbinamentoPostoConvenzione p = new AbbinamentoPostoConvenzione();
                p.Posto.Riga = (int)riga.Cells["fila"].Value;
                p.Posto.Colonna = (int)riga.Cells["colonna"].Value;
                p.Posto.Settore = Settore;
                p.Convenzione = Convenzione;
                p.Dal = (DateTime)riga.Cells["dal"].Value;
                p.Al = (DateTime)riga.Cells["al"].Value;
                return p;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void CopyToolStripMenuItemClick(object sender, EventArgs e)
        {
            Griglia.CopyToClip();
        }

        private void PasteCtrlVToolStripMenuItemClick(object sender, EventArgs e)
        {
            Griglia.PasteFromClipboard();
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            SalvaAbbinamenti();
            CaricoDatiSettore();
        }

        private void CboSettoriSelectedIndexChanged(object sender, EventArgs e)
        {
            Settore = cboSettori.SelectedItem as Settore;
        }

        private void CopyToolStripMenuItemClick1(object sender, EventArgs e)
        {
            Griglia.CopyToClip();
        }

        private void PasteCtrlVToolStripMenuItemClick1(object sender, EventArgs e)
        {
            Griglia.PasteFromClipboard();
        }

        private void Button1Click(object sender, EventArgs e)
        {
            EliminaAbbinamenti();
        }

        private void EliminaAbbinamenti()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<AbbinamentoPostoConvenzione> elementi = new List<AbbinamentoPostoConvenzione>();
            foreach (DataGridViewRow riga in Griglia.SelectedRows)
            {
                if (riga.Cells["fila"].Tag != null)
                {
                    elementi.Add(riga.Cells["fila"].Tag as AbbinamentoPostoConvenzione);
                }
            }
            foreach (DataGridViewRow riga in Griglia.SelectedRows)
            {
                Griglia.Rows.Remove(riga);
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoAna.Delete(elementi);
        }

        private void Aggiungi100RigheToolStripMenuItemClick(object sender, EventArgs e)
        {
            for (int i = 0; i < 100; i++)
            {
                Griglia.Rows.Add();
            }
        }
    }
}
