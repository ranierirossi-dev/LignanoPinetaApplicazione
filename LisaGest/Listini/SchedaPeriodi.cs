using Repository.Listini;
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
    public partial class SchedaPeriodi : Form
    {
        public Periodi Periodo { get; set; }

        public event EventHandler<ModifiedEventArgs> UpdPeriodo;
        public event EventHandler<ModifiedEventArgs> NewPeriodo;
        public class ModifiedEventArgs : EventArgs
        {
            public Periodi  Periodo { get; set; }
        }
        public SchedaPeriodi()
        {
            InitializeComponent();

            List<Stagionalita> stagionalita = Program.ProxyProgramma.RepositoryAttivo.RepoTariffe.GetStagionalita();
            cboStagionalita.DisplayMember = "descrizione";
            cboStagionalita.ValueMember = "id";
            cboStagionalita.DataSource = stagionalita;
        }
        private void SchedaPeriodi_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Periodo, "ID");
            cboStagionalita.DataBindings.Add("selecteditem", Periodo, "stagionalita");
            dtaDal.DataBindings.Add("value", Periodo, "dal");
            dtaAl.DataBindings.Add("value", Periodo, "al");
        }
        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Periodo.ID == 0)
            {
                if (NewPeriodo != null)
                    NewPeriodo(this, new ModifiedEventArgs() { Periodo = this.Periodo });
            }
            else
            {
                if (UpdPeriodo != null)
                    UpdPeriodo(this, new ModifiedEventArgs() { Periodo = this.Periodo });
            }
            Close();
        }

        private void dtaDal_ValueChanged(object sender, EventArgs e)
        {
            dtaAl.MinDate = dtaDal.Value.Date;
        }

    }
}
