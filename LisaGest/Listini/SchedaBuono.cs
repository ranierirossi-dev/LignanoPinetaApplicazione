using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Incassi;
using Repository.Pacchetti;

namespace DrBeachAdmin.Listini
{
    public partial class SchedaBuono : Form
    {
        public Buono Buono { get; set; }

        public event EventHandler<ModifiedEventArgs> UpdBuono;
        public event EventHandler<ModifiedEventArgs> NewBuono;
        public class ModifiedEventArgs : EventArgs
        {
            public Buono Buono { get; set; }
        }

        public SchedaBuono()
        {
            InitializeComponent();
        }

        private void SchedaIva_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Buono, "ID");
            txtCodice.DataBindings.Add("text", Buono, "codice");
            numImporto.DataBindings.Add("text", Buono, "importo");
            dtaDataUtilizzo.DataBindings.Add("text", Buono, "datautilizzo");
            chkUtilizzato.DataBindings.Add("checked", Buono, "utilizzato");
            
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Buono.ID == 0)
            {
                if (NewBuono != null)
                    NewBuono(this, new ModifiedEventArgs() { Buono = this.Buono });
            }
            else
            {
                if (UpdBuono != null)
                    UpdBuono(this, new ModifiedEventArgs() { Buono = this.Buono });
            }
            Close();
        }


    }
}
