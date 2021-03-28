using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Pacchetti;

namespace DrBeachAdmin.Pacchetti
{
    public partial class SchedaIva : Form
    {
        public Iva Iva { get; set; }

        public event EventHandler<ModifiedEventArgs> UpdIva;
        public event EventHandler<ModifiedEventArgs> NewIva;
        public class ModifiedEventArgs : EventArgs
        {
            public Iva Iva { get; set; }
        }

        public SchedaIva()
        {
            InitializeComponent();
        }

        private void SchedaIva_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Iva, "ID");
            txtSigla.DataBindings.Add("text", Iva, "sigla");
            txtDescrizione.DataBindings.Add("text", Iva, "descrizione");
            numValore.DataBindings.Add("text", Iva, "aliquota");
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Iva.ID == 0)
            {
                if (NewIva != null)
                    NewIva(this, new ModifiedEventArgs() { Iva = this.Iva });
            }
            else
            {
                if (UpdIva != null)
                    UpdIva(this, new ModifiedEventArgs() { Iva = this.Iva });
            }
            Close();
        }


    }
}
