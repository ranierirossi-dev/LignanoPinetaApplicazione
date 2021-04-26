using Repository.Anagrafiche;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DrBeachAdmin.Anagrafiche
{
    public partial class SchedaPuntovendita : Form
    {
        public PuntoVendita Punto { get; set; }

        public event EventHandler<ModifiedEventArgs> UpdPunto;
        public event EventHandler<ModifiedEventArgs> NewPunto;
        public class ModifiedEventArgs : EventArgs
        {
            public PuntoVendita Punto { get; set; }
        }
        
        public SchedaPuntovendita()
        {
            InitializeComponent();
        }

        private void SchedaPuntovendita_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Punto, "id");
            txtInsegna.DataBindings.Add("text", Punto, "insegna");
            txtIpKube.DataBindings.Add("text", Punto, "ipkube");
            txtPortaKube.DataBindings.Add("text", Punto, "portakube");
            txtOrarioMezza.DataBindings.Add("text", Punto, "orariomezzagiornata");
            txtIndirizzo.DataBindings.Add("text", Punto, "indirizzo");
            txtCap.DataBindings.Add("text", Punto, "cap");
            txtLocalita.DataBindings.Add("text", Punto, "localita");
            txtProvincia.DataBindings.Add("text", Punto, "provincia");
            txtStato.DataBindings.Add("text", Punto, "stato");
            txtTelefono.DataBindings.Add("text", Punto, "telefono");
            //txtEmail.DataBindings.Add("text", Punto, "email1");

        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Punto.ID == 0)
            {
                if (NewPunto != null)
                    NewPunto(this, new ModifiedEventArgs() { Punto = this.Punto });
            }
            else
            {
                if (UpdPunto!=null)
                    UpdPunto(this, new ModifiedEventArgs() { Punto = this.Punto });
            }
            Close();
        }

        private void btnSettoriAssociati_Click(object sender, EventArgs e)
        {
            SchedaPuntiVenditaSettori frm = new SchedaPuntiVenditaSettori();
            frm.PuntoVendita = Punto;
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }
    }

}
