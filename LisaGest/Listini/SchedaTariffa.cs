using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Listini;
using Repository.Proxy;

namespace DrBeachAdmin.Listini
{
    public partial class SchedaTariffa : Form
    {
        public Tariffa Tariffa { get; set; }

        public event EventHandler<ModifiedEventArgs> UpdTariffa;
        public event EventHandler<ModifiedEventArgs> NewTariffa;
        public class ModifiedEventArgs : EventArgs
        {
            public Tariffa Tariffa { get; set; }
        }

        public SchedaTariffa()
        {
            InitializeComponent();

            cboListino.DisplayMember = "descrizione";
            cboListino.ValueMember = "id";
            cboListino.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetListini();
            
            cboStagionalita.DisplayMember = "descrizione";
            cboStagionalita.ValueMember = "id";
            cboStagionalita.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetStagionalita();

            cboPosizione.DisplayMember = "descrizione";
            cboPosizione.ValueMember = "id";
            cboPosizione.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetPosizioni();

            cboPacchetto.DisplayMember = "descrizione";
            cboPacchetto.ValueMember = "id";
            cboPacchetto.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetPacchetti();

            cboIntervallo.DisplayMember = "descrizione";
            cboIntervallo.ValueMember = "id";
            cboIntervallo.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetIntervalloGiorni();

        }

        private void SchedaTariffa_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Tariffa, "ID");
            cboListino.DataBindings.Add("selecteditem", Tariffa, "listino");
            cboPacchetto.DataBindings.Add("selecteditem", Tariffa, "stagionalita");
            cboPosizione.DataBindings.Add("selecteditem", Tariffa, "posizione");
            cboIntervallo.DataBindings.Add("selecteditem", Tariffa, "intervallogiorni");
            cboStagionalita.DataBindings.Add("selecteditem", Tariffa, "stagionalita");
            numImporto.DataBindings.Add("text", Tariffa, "importo");
            numDivisore.DataBindings.Add("text", Tariffa, "divisore");
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Tariffa.ID == 0)
            {
                if (NewTariffa != null)
                    NewTariffa(this, new ModifiedEventArgs() { Tariffa = this.Tariffa });
            }
            else
            {
                if (UpdTariffa != null)
                    UpdTariffa(this, new ModifiedEventArgs() { Tariffa = this.Tariffa });
            }
            Close();
        }

    }
}
