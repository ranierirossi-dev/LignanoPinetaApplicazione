using Repository.Pacchetti;
using Repository.Proxy;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DrBeachAdmin.Listini
{
    public partial class SchedaComposizionePacchetto : Form
    {
        public ComposizionePacchetto Composizione { get; set; }

        public event EventHandler<ModifiedEventArgs> UpdComposizione;
        public event EventHandler<ModifiedEventArgs> NewComposizione;
        public class ModifiedEventArgs : EventArgs
        {
            public ComposizionePacchetto Composizione { get; set; }
        }

        public SchedaComposizionePacchetto()
        {
            InitializeComponent();
            List<Materiale> materiale = Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetMateriale();
            cboMateriale.DisplayMember = "descrizione";
            cboMateriale.ValueMember = "id";
            cboMateriale.DataSource = materiale;
        }

        private void SchedaComposizionePacchetto_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Composizione, "ID");
            cboMateriale.DataBindings.Add("selecteditem", Composizione, "materiale");
            numQta.DataBindings.Add("text", Composizione, "qta");
            txtPacchetto.DataBindings.Add("text", Composizione, "pacchetto.descrizione");
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Composizione.ID == 0)
            {
                if (NewComposizione != null)
                    NewComposizione(this, new ModifiedEventArgs() { Composizione = this.Composizione });
            }
            else
            {
                if (UpdComposizione != null)
                    UpdComposizione(this, new ModifiedEventArgs() { Composizione = this.Composizione });
            }
            Close();
        }


    }
}
