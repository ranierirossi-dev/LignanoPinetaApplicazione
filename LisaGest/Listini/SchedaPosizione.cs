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
    public partial class SchedaPosizione : Form
    {
        public Posizione Posizione { get; set; }


        public event EventHandler<ModifiedEventArgs> UpdPosizione;
        public event EventHandler<ModifiedEventArgs> NewPosizione;
        public class ModifiedEventArgs : EventArgs
        {
            public Posizione Posizione { get; set; }
        }

        public SchedaPosizione()
        {
            InitializeComponent();
        }

        private void SchedaPosizione_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Posizione, "ID");
            txtDescrizione.DataBindings.Add("text", Posizione, "descrizione");
            txtSigla.DataBindings.Add("text", Posizione, "sigla");
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Posizione.ID == 0)
            {
                if (NewPosizione != null)
                    NewPosizione(this, new ModifiedEventArgs() { Posizione = this.Posizione });
            }
            else
            {
                if (UpdPosizione != null)
                    UpdPosizione(this, new ModifiedEventArgs() { Posizione = this.Posizione });
            }
            Close();
        }


    }
}
