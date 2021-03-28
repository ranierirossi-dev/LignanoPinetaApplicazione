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
    public partial class SchedaMateriale : Form
    {
        public Materiale Materiale { get; set; }

        public event EventHandler<ModifiedEventArgs> UpdMateriale;
        public event EventHandler<ModifiedEventArgs> NewMateriale;
        public class ModifiedEventArgs : EventArgs
        {
            public Materiale Materiale { get; set; }
        }
        
        public SchedaMateriale()
        {
            InitializeComponent();
        }

        private void SchedaMateriale_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Materiale, "ID");
            txtDescrizione.DataBindings.Add("text", Materiale, "descrizione");
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Materiale.ID == 0)
            {
                if (NewMateriale != null)
                    NewMateriale(this, new ModifiedEventArgs() { Materiale = this.Materiale });
            }
            else
            {
                if (UpdMateriale != null)
                    UpdMateriale(this, new ModifiedEventArgs() { Materiale = this.Materiale });
            }
            Close();
        }
    }
}
