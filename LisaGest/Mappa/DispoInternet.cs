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

using Repository.Proxy;
using Repository.Anagrafiche;

namespace DrBeachAdmin.Mappa
{
    public partial class DispoInternet : Form
    {
        private int tipoVisualizzazione;
        private int TipoVisualizzazione 
        {
            get 
            { 
                return tipoVisualizzazione;
            }

            set
            {
                tipoVisualizzazione=value;

            }
        }

        public Settore Settore { get; set; }

        public DispoInternet()
        {
            InitializeComponent();
        }

        private void PostiSettore_Load(object sender, EventArgs e)
        {

            lblNomeSettore.Text = Settore.Zona.Descrizione + " - " + Settore.Descrizione;

            CreazioneGriglia();

            radioInsegne.Checked = true;

            cboPosizioni.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetPosizioni();
            
            cboPosizioni.DisplayMember = "Descrizione";
            cboPosizioni.ValueMember = "ID";

            cboPacchetti.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetPacchetti();
            cboPacchetti.DisplayMember = "Descrizione";
            cboPacchetti.ValueMember = "ID";

            cboBagnini.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetBagnini();
            cboBagnini.DisplayMember = "Nominativo";
            cboBagnini.ValueMember = "ID";

            cboConvenzioni.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetConvenzioni();
            cboConvenzioni.DisplayMember = "Insegna";
            cboConvenzioni.ValueMember = "ID";
        }

        private void CreazioneGriglia()
        {
            Griglia.Columns.Clear();
            Griglia.Rows.Clear();

            
            Griglia.AllowUserToAddRows = false;
            Griglia.AllowUserToDeleteRows = false;

            //composizione delle colonne
            Griglia.Columns.Add("fila", "Fila");
            for (int i = 1; i <= Settore.Colonne; i++)
            {
                Griglia.Columns.Add(i.ToString(), i.ToString());
            }
            //composizione delle righe
            if (Settore.Righe != 0)
                Griglia.Rows.Add(Settore.Righe);


            for (int i = 0; i < Settore.Righe; i++)
            {
                Griglia.Rows[i].Cells[0].Value = (i + 1).ToString();
            }

            // definizione della colonna delle file
            Griglia.Columns[0].Frozen = true;
            Griglia.Columns[0].ReadOnly = true;
            Griglia.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;


            for (int i = 1; i <= Settore.Colonne; i++)
            {
                Griglia.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
        }
        
        private void CaricoDatiSettore()
        {
            CreazioneGriglia();

            List<Posto> lp = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetPosti(Settore);
            for (int riga = 1; riga <= Settore.Righe; riga++)
            {
                for (int colonna = 1; colonna <= Settore.Colonne; colonna++)
                {
                    if (lp.Exists(p => p.Riga == riga && p.Colonna == colonna))
                    {
                        if (TipoVisualizzazione==1)
                            if (lp.Exists(p => p.Riga == riga && p.Colonna == colonna))
                                Griglia.Rows[riga - 1].Cells[colonna].Value = lp.Single(p => p.Riga == riga && p.Colonna == colonna).Insegna;
                            else
                                Griglia.Rows[riga - 1].Cells[colonna].Value = "";

                        if (TipoVisualizzazione == 2)
                            if (lp.Exists(p => p.Riga == riga && p.Colonna == colonna))
                                Griglia.Rows[riga - 1].Cells[colonna].Value = lp.Single(p => p.Riga == riga && p.Colonna == colonna).Posizione.Sigla;
                            else
                                Griglia.Rows[riga - 1].Cells[colonna].Value = "";

                        if (TipoVisualizzazione == 3)
                            if (lp.Exists(p => p.Riga == riga && p.Colonna == colonna))
                                Griglia.Rows[riga - 1].Cells[colonna].Value = lp.Single(p => p.Riga == riga && p.Colonna == colonna).PacchettoPredefinito.Sigla;
                            else
                                Griglia.Rows[riga - 1].Cells[colonna].Value = "";

                        if (TipoVisualizzazione == 4)
                            if (lp.Exists(p => p.Riga == riga && p.Colonna == colonna))
                                Griglia.Rows[riga - 1].Cells[colonna].Value = lp.Single(p => p.Riga == riga && p.Colonna == colonna).BagninoPredefinito.Nominativo;
                            else
                                Griglia.Rows[riga - 1].Cells[colonna].Value = "";

                        if (TipoVisualizzazione == 5)
                            if (lp.Exists(p => p.Riga == riga && p.Colonna == colonna))
                                Griglia.Rows[riga - 1].Cells[colonna].Value = lp.Single(p => p.Riga == riga && p.Colonna == colonna).ConvenzionePredefinita.Insegna;
                            else
                                Griglia.Rows[riga - 1].Cells[colonna].Value = "";


                        Griglia.Rows[riga - 1].Cells[colonna].Tag = lp.Single(p => p.Riga == riga && p.Colonna == colonna);
                        Griglia.Rows[riga - 1].Cells[colonna].Style.BackColor = Color.Aqua;
                    }
                }
            }
        }

        private void BtnSalvaClick(object sender, EventArgs e)
        {
            if (TipoVisualizzazione == 1) SalvaInsegne();
            if (TipoVisualizzazione == 2) SalvaPosizioni();
            if (TipoVisualizzazione == 3) SalvaPacchetti();
            if (TipoVisualizzazione == 4) SalvaBagnini();
            if (TipoVisualizzazione == 5) SalvaConvenzioni();
        }

        private void EliminaPostiSelezionati()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<Posto> posti = new List<Posto>();
            foreach (DataGridViewCell cella in Griglia.SelectedCells)
            {
                if (cella.Tag != null)
                {
                    posti.Add(cella.Tag as Posto);
                    cella.Value = "";
                    cella.Tag = null;
                }
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Delete(posti);
        }

        private void EliminaPostiVuoti()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<Posto> posti = new List<Posto>();
            foreach (DataGridViewRow riga in Griglia.Rows)
            {
                foreach (DataGridViewCell cella in riga.Cells)
                {
                    if (cella.ColumnIndex != 0)
                    {
                        if (cella.Value != null)
                        {
                            if (cella.Value.ToString() == "")
                            {
                                Posto p = cella.Tag as Posto;
                                posti.Add(p);
                            }
                        }
                        if (cella.Value == null)
                        {
                            // SE IL POSTO E' STATO CANCELLATO, TROVO IL TAG MA NON L'INSEGNA
                            if (cella.Tag != null)
                            {
                                Posto p = cella.Tag as Posto;
                                posti.Add(p);
                            }
                        }
                    }
                }
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Delete(posti);
        }
        
        
        private void SalvaInsegne()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<Posto> posti = new List<Posto>();

            EliminaPostiVuoti();

            posti.Clear();
            foreach (DataGridViewRow riga in Griglia.Rows)
            {
                foreach (DataGridViewCell cella in riga.Cells)
                {
                    if (cella.ColumnIndex != 0)
                    {
                        if (cella.Value != null && cella.Value.ToString() != string.Empty)
                        {
                            // SE IL POSTO E' STATO CREATO
                            if (cella.Tag == null)
                                posti.Add(new Posto()
                                {
                                    Visibile = true,
                                    Colonna = cella.ColumnIndex,
                                    Riga = cella.RowIndex + 1,
                                    Insegna = cella.Value.ToString(),
                                    Insegna2 = cella.Value.ToString(),
                                    Settore = Settore,
                                    Posizione = new Posizione() { ID = Program.ProxyProgramma.Posizioni.First().ID },
                                    Origine = new PointF(25 * cella.ColumnIndex, 25 * (cella.RowIndex+1)),
                                    Dimensioni = new SizeF(25, 25),
                                    BagninoPredefinito = new Bagnino() { ID = Program.ProxyProgramma.Bagnini.First().ID }
                                });
                            else // SE IL POSTO E' STATO MODIFICATO
                            {
                                Posto p = cella.Tag as Posto;
                                p.Insegna = cella.Value.ToString();
                                posti.Add(p);
                            }
                        }
                    }
                }
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(posti);
        }

        private void SalvaPosizioni()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<Posto> posti = new List<Posto>();
            List<Posizione> posizioni = cboPosizioni.DataSource as List<Posizione>;

            foreach (DataGridViewRow riga in Griglia.Rows)
            {
                foreach (DataGridViewCell cella in riga.Cells)
                {
                    if (cella.ColumnIndex != 0)
                    {
                        if (cella.Value != null)
                        {
                            // IL POSTO DEVE GIA' ESISTERE
                            if (cella.Tag != null)
                            {
                                Posto p = cella.Tag as Posto;
                                if (posizioni.Exists(pos => pos.Sigla == cella.Value.ToString()))
                                {
                                    p.Posizione = posizioni.SingleOrDefault(pos => pos.Sigla == cella.Value.ToString());
                                    posti.Add(p);
                                }
                            }
                        }
                    }
                }
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(posti);
        }


        private void SalvaBagnini()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<Posto> posti = new List<Posto>();
            List<Bagnino> bagnini = cboBagnini.DataSource as List<Bagnino>;

            foreach (DataGridViewRow riga in Griglia.Rows)
            {
                foreach (DataGridViewCell cella in riga.Cells)
                {
                    if (cella.ColumnIndex != 0)
                    {
                        if (cella.Value != null)
                        {
                            // IL POSTO DEVE GIA' ESISTERE
                            if (cella.Tag != null)
                            {
                                Posto p = cella.Tag as Posto;
                                if (bagnini.Exists(b => b.Nominativo == cella.Value.ToString()))
                                {
                                    p.BagninoPredefinito = bagnini.Find(pos => pos.Nominativo == cella.Value.ToString());
                                    posti.Add(p);
                                }
                            }
                        }
                    }
                }
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(posti);
        }

        private void SalvaConvenzioni()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<Posto> posti = new List<Posto>();
            List<Convenzione> convenzioni = cboConvenzioni.DataSource as List<Convenzione>;

            foreach (DataGridViewRow riga in Griglia.Rows)
            {
                foreach (DataGridViewCell cella in riga.Cells)
                {
                    if (cella.ColumnIndex != 0)
                    {
                        if (cella.Value != null)
                        {
                            // IL POSTO DEVE GIA' ESISTERE
                            if (cella.Tag != null)
                            {
                                Posto p = cella.Tag as Posto;
                                if (convenzioni.Exists(b => b.Insegna == cella.Value.ToString()))
                                {
                                    p.ConvenzionePredefinita = convenzioni.Find(pos => pos.Insegna== cella.Value.ToString());
                                    posti.Add(p);
                                }
                            }
                        }
                    }
                }
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(posti);
        }

        private void SalvaPacchetti()
        {
            // PRIMA CANCELLO I POSTI CHE NON SONO PIU' VALIDI
            List<Posto> posti = new List<Posto>();
            List<Pacchetto> pacchetti = cboPacchetti.DataSource as List<Pacchetto>;

            foreach (DataGridViewRow riga in Griglia.Rows)
            {
                foreach (DataGridViewCell cella in riga.Cells)
                {
                    if (cella.ColumnIndex != 0)
                    {
                        if (cella.Value != null)
                        {
                            // IL POSTO DEVE GIA' ESISTERE
                            if (cella.Tag != null)
                            {
                                Posto p = cella.Tag as Posto;
                                if (pacchetti.Exists(pac => pac.Sigla == cella.Value.ToString()))
                                {
                                    p.PacchettoPredefinito = pacchetti.SingleOrDefault(pac => pac.Sigla == cella.Value.ToString());
                                    posti.Add(p);
                                }
                            }
                        }
                    }
                }
            }
            Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(posti);
        }

        private void ApplicaPosizioneSelezionata(string posizione)
        {
            foreach (DataGridViewCell cella in Griglia.SelectedCells)
            {
                if (cella.Tag!=null)
                    cella.Value = posizione;
            }
        }

        private void ApplicaPacchettoPredefinito(string pacchetto)
        {
            foreach (DataGridViewCell cella in Griglia.SelectedCells)
            {
                if (cella.Tag != null)
                    cella.Value = pacchetto;
            }
        }

        private void ApplicaBagninoPredefinito(string bagnino)
        {
            foreach (DataGridViewCell cella in Griglia.SelectedCells)
            {
                if (cella.Tag != null)
                    cella.Value = bagnino;
            }
        }

        private void ApplicaConvenzionePredefinita(string convenzione)
        {
            foreach (DataGridViewCell cella in Griglia.SelectedCells)
            {
                if (cella.Tag != null)
                    cella.Value = convenzione;
            }
        }

        private void SelezioneVisualizzazione(object sender, EventArgs e)
        {
            TipoVisualizzazione = 1;


            if (radioInternetDispo.Checked)
            {
                TipoVisualizzazione = 5;
                panelInsegne.Visible = false;
                panelPacchetti.Visible = false;
                panelPosizioni.Visible = false;
                panelBagnini.Visible = false;
                panelDispo.Visible = true;
            }

            if (radioInsegne.Checked)
            {
                TipoVisualizzazione = 1;
                panelInsegne.Visible = true;
                panelPacchetti.Visible = false;
                panelPosizioni.Visible = false;
                panelBagnini.Visible = false;
                panelDispo.Visible = false;
            }
            if (radioPosizioni.Checked)
            {
                TipoVisualizzazione = 2;
                panelPosizioni.Visible = true;
                panelPacchetti.Visible = false;
                panelInsegne.Visible = false;
                panelBagnini.Visible = false;
                panelDispo.Visible = false;
            }
            if (radioPacchetti.Checked)
            {
                TipoVisualizzazione = 3;
                panelPacchetti.Visible = true;
                panelPosizioni.Visible = false;
                panelInsegne.Visible = false;
                panelBagnini.Visible = false;
                panelDispo.Visible = false;
            }
            if (radioBagnini.Checked)
            {
                TipoVisualizzazione = 4;
                panelPacchetti.Visible = false;
                panelPosizioni.Visible = false;
                panelInsegne.Visible = false;
                panelBagnini.Visible = true;
                panelDispo.Visible = false;
            }

            CaricoDatiSettore();
        }

        private void BtnApplicaPosizioniClick(object sender, EventArgs e)
        {
            ApplicaPosizioneSelezionata((cboPosizioni.SelectedItem as Posizione).Sigla);
        }

        private void BtnApplicaPacchettiPredefinitiClick(object sender, EventArgs e)
        {
            ApplicaPacchettoPredefinito( (cboPacchetti.SelectedItem as Pacchetto).Sigla);
        }

        private void BtnApplicaSerieClick(object sender, EventArgs e)
        {
            int numero = 0;

            foreach (DataGridViewRow riga in Griglia.Rows)
            {
                foreach (DataGridViewCell cella in riga.Cells)
                {
                    if (cella.Selected && cella.Value != null)
                    {
                        if (int.TryParse(cella.Value.ToString(), out numero))
                        {
                            break;
                        }
                    }
                }
                if (numero != 0) break;
            }
            ApplicaSerieNumerica(numero);

        }

        private void ApplicaSerieNumerica(int numeroIniziale)
        {
            foreach (DataGridViewRow riga in Griglia.Rows)
            {
                foreach (DataGridViewCell cella in riga.Cells)
                {
                    if (cella.Selected)
                    {
                        cella.Value = numeroIniziale++.ToString();
                    }
                }
            }
        }

        private void Button1Click(object sender, EventArgs e)
        {
            EliminaPostiSelezionati();
        }
        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Griglia.CopyToClip();
        }

        private void pasteCtrlVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Griglia.PasteFromClipboard();
        }

        private void Griglia_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnApplicaBagnini_Click(object sender, EventArgs e)
        {
            ApplicaBagninoPredefinito((cboBagnini.SelectedItem as Bagnino).Nominativo);
        }

        private void btnApplicaConvenzione_Click(object sender, EventArgs e)
        {
            ApplicaConvenzionePredefinita((cboConvenzioni.SelectedItem as Convenzione).Insegna);
        }
    }


}
