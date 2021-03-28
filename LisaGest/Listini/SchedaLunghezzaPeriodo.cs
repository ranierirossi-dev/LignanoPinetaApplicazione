using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Listini;

namespace DrBeachAdmin.Listini
{
    public partial class SchedaLunghezzaPeriodo : Form
    {
        public IntervalloGiorni Intervallo;
        public event EventHandler<ModifiedEventArgs> UpdIntervallo;
        public event EventHandler<ModifiedEventArgs> NewIntervallo;
        public class ModifiedEventArgs : EventArgs
        {
            public IntervalloGiorni Intervallo { get; set; }
        }
        
        public SchedaLunghezzaPeriodo()
        {
            InitializeComponent();
        }

        private void SchedaLunghezzaPeriodo_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Intervallo, "ID");
            txtDescrizione.DataBindings.Add("text", Intervallo, "descrizione");
            numDa.DataBindings.Add("text", Intervallo, "da");
            numA.DataBindings.Add("text", Intervallo, "a");
            chkStagionale.DataBindings.Add("checked", Intervallo, "stagionale");
        }

        ////////////////////////////////////////

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Intervallo.ID == 0)
            {
                if (NewIntervallo != null)
                    NewIntervallo(this, new ModifiedEventArgs() { Intervallo = this.Intervallo });
            }
            else
            {
                if (UpdIntervallo != null)
                    UpdIntervallo(this, new ModifiedEventArgs() { Intervallo = this.Intervallo });
            }
            Close();
        }
    }
}
