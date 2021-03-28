using Repository.Listini;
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
    public partial class SchedaStagionalita : Form
    {
        public Stagionalita Stagionalita { get; set; }


        public event EventHandler<ModifiedEventArgs> UpdStagionalita;
        public event EventHandler<ModifiedEventArgs> NewStagionalita;
        public class ModifiedEventArgs : EventArgs
        {
            public Stagionalita Stagionalita { get; set; }
        }

        public SchedaStagionalita()
        {
            InitializeComponent();
        }

        private void SchedaStagionalita_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Stagionalita, "ID");
            txtDescrizione.DataBindings.Add("text", Stagionalita, "descrizione");
            numPriorita.DataBindings.Add("text", Stagionalita, "priorita");
            chkStagionale.DataBindings.Add("checked", Stagionalita, "stagionale");
            numAnno.DataBindings.Add("text", Stagionalita, "anno");
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Stagionalita.ID == 0)
            {
                if (NewStagionalita != null)
                    NewStagionalita(this, new ModifiedEventArgs() { Stagionalita = this.Stagionalita });
            }
            else
            {
                if (UpdStagionalita != null)
                    UpdStagionalita(this, new ModifiedEventArgs() { Stagionalita = this.Stagionalita });
            }
            Close();
        }


    }
}
