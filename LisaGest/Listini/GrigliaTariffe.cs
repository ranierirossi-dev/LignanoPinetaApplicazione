using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Repository.Listini;
using Repository.Pacchetti;
using Repository.Proxy;

namespace DrBeachAdmin.Listini
{
    public partial class GrigliaTariffe : Form
    {

        
        public Listino Listino { get; set; }
        public Pacchetto Pacchetto { get; set; }

        public GrigliaTariffe()
        {
            InitializeComponent();
        }

        private void SchedaTariffe_Load(object sender, EventArgs e)
        {
            lblTitolo.Text = string.Format("Griglia {0}-{1}", Listino.Descrizione, Pacchetto.Descrizione);
            CaricamentoVergine();
        }

        private void CopyClipboard()
        {
            try
            {
                DataObject d = Griglia.GetClipboardContent();
                Clipboard.SetDataObject(d);
            }
            catch (Exception)
            {
            }
        }

        private void PasteClipboard()
        {
            try
            {
                string s = Clipboard.GetText();
                string[] lines = s.Split('\n');
                int iFail = 0, iRow = Griglia.CurrentCell.RowIndex;
                int iCol = Griglia.CurrentCell.ColumnIndex;
                DataGridViewCell oCell;
                foreach (string line in lines)
                {
                    if (iRow < Griglia.RowCount && line.Length > 0)
                    {
                        string[] sCells = line.Split('\t');
                        for (int i = 0; i < sCells.GetLength(0); ++i)
                        {
                            if (iCol + i < this.Griglia.ColumnCount)
                            {
                                oCell = Griglia[iCol + i, iRow];
                                if (!oCell.ReadOnly)
                                {
                                    if (oCell.Value.ToString() != sCells[i])
                                    {
                                        oCell.Value = Convert.ChangeType(sCells[i], oCell.ValueType);
                                        oCell.Style.BackColor = Color.Tomato;
                                    }
                                    else
                                        iFail++;//only traps a fail if the data has changed and you are pasting into a read only cell
                                }
                            }
                            else
                            { break; }
                        }
                        iRow++;
                    }
                    else
                    { break; }
                    if (iFail > 0)
                        MessageBox.Show(string.Format("{0} updates failed due to read only column setting", iFail));
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("The data you pasted is in the wrong format for the cell");
                return;
            }
        }

        void CaricamentoVergine()
        {

            var lposizioni = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetPosizioni();
            var lstag = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetStagionalita();
            var linter = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetIntervalloGiorni();


            if (!linter.Exists(i => i.Stagionale))
            {
                MessageBox.Show("Inserire un Intervallo giorni stagionale, altrimenti non posso creare le tariffe.", "Tariffe", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            Griglia.Columns.Clear();
            Griglia.Rows.Clear();

            List<Tariffa> lista = new List<Tariffa>();

            // inserimento delle righe per raccogliere le tariffe stagionali (che hanno la stagionalità filler)
            foreach (Posizione posizione in lposizioni)
            {
                foreach (Stagionalita stagionalita in lstag.Where(x=> x.Stagionale))
                {
                    foreach (IntervalloGiorni intervallo in linter.Where(x=> x.Stagionale))
                    {
                        lista.Add(new Tariffa() { Pacchetto = this.Pacchetto, Listino = this.Listino, Posizione = posizione, Stagionalita = stagionalita, IntervalloGiorni = intervallo, Importo = 0, ImportoMezza = 0, Divisore = 1 });
                    }
                }
            }


            foreach (Posizione posizione in lposizioni)
            {
                foreach (Stagionalita stagionalita in lstag.Where(x => !x.Stagionale))
                {
                    foreach (IntervalloGiorni intervallo in linter.Where(x => !x.Stagionale))
                    {
                        if (!intervallo.Stagionale)
                            lista.Add(new Tariffa() {Pacchetto=this.Pacchetto, Listino=this.Listino, Posizione=posizione,Stagionalita=stagionalita, IntervalloGiorni=intervallo, Importo=0, ImportoMezza=0, Divisore=1 });
                    }
                }
            }

            List<Tariffa> tariffe = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetTariffe(Listino, Pacchetto);

            foreach (Tariffa valore in lista)
            {
                if (tariffe.Exists(t=> valore.EqualsLogico(t) ))
                {
                    Tariffa tariffa = tariffe.First(t => valore.EqualsLogico(t));
                    valore.ID = tariffa.ID;
                    valore.Importo = tariffa.Importo;
                    valore.ImportoMezza = tariffa.ImportoMezza;
                    valore.Divisore = tariffa.Divisore;
                }
            }

            Griglia.DataSource = lista;

            Griglia.Columns["id"].ReadOnly = true;
            Griglia.Columns["listino"].ReadOnly = true;
            Griglia.Columns["pacchetto"].ReadOnly = true;
            Griglia.Columns["posizione"].ReadOnly = true;
            Griglia.Columns["stagionalita"].ReadOnly = true;
            Griglia.Columns["intervallogiorni"].ReadOnly = true;
            Griglia.Columns["importo"].DefaultCellStyle.Format = "0.00000000";
        }

        private void BtnSalvaClick(object sender, EventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.Save(Griglia.DataSource as List<Tariffa>);
            Griglia.Refresh();
            //Griglia.DataSource = Griglia.DataSource as List<Tariffa>;
        }

        private void CopyToolStripMenuItemClick(object sender, EventArgs e)
        {
            CopyClipboard();
        }

        private void PasteCtrlVToolStripMenuItemClick(object sender, EventArgs e)
        {
            PasteClipboard();
        }

        private void Griglia_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
