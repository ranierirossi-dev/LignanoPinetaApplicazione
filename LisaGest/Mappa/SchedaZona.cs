using Repository.Mappa;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DrBeachAdmin.Mappa
{
    public partial class SchedaZona : Form
    {
        public Zona Zona { get; set; }


        public event EventHandler<ModifiedEventArgs> UpdZona;
        public event EventHandler<ModifiedEventArgs> NewZona;
        public class ModifiedEventArgs : EventArgs
        {
            public Zona Zona { get; set; }
        }

        public SchedaZona()
        {
            InitializeComponent();
            


        }

        private void SchedaZona_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Zona, "ID");
            txtDescrizione.DataBindings.Add("text", Zona, "descrizione");
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Zona.ID == 0)
            {
                if (NewZona != null)
                    NewZona(this, new ModifiedEventArgs() { Zona = this.Zona });
            }
            else
            {
                if (UpdZona != null)
                    UpdZona(this, new ModifiedEventArgs() { Zona = this.Zona });
            }
            Close();
        }
    }
}
