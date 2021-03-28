using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Anagrafiche;

namespace DrBeachAdmin.Anagrafiche
{
    public partial class SchedaConvenzione : Form
    {
        public Convenzione Convenzione { get; set; }


        public event EventHandler<ModifiedEventArgs> UpdConvenzione;
        public event EventHandler<ModifiedEventArgs> NewConvenzione;
        public class ModifiedEventArgs : EventArgs
        {
            public Convenzione Convenzione { get; set; }
        }

        public SchedaConvenzione()
        {
            InitializeComponent();
        }

        private void SchedaConvenzione_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Convenzione, "id");
            txtDataRegistrazione.DataBindings.Add("text", Convenzione, "id");
            txtInsegna.DataBindings.Add("text", Convenzione, "insegna");
            lblColore.DataBindings.Add("backcolor", Convenzione, "colore");
            txtUsername.DataBindings.Add("text", Convenzione, "username");
            txtPassword.DataBindings.Add("text", Convenzione, "password");
            txtRagSoc1.DataBindings.Add("text", Convenzione, "ragsoc1");
            txtRagSoc2.DataBindings.Add("text", Convenzione, "ragsoc2");
            txtIndirizzo.DataBindings.Add("text", Convenzione, "indirizzo");
            txtCap.DataBindings.Add("text", Convenzione, "cap");
            txtLocalita.DataBindings.Add("text", Convenzione, "localita");
            txtProvincia.DataBindings.Add("text", Convenzione, "provincia");
            txtStato.DataBindings.Add("text", Convenzione, "stato");
            txtCf.DataBindings.Add("text", Convenzione, "codicefiscale");
            txtPi.DataBindings.Add("text", Convenzione, "partitaiva");
            txtEmail1.DataBindings.Add("text", Convenzione, "email1");
            txtEmail2.DataBindings.Add("text", Convenzione, "email2");
            txtTelefono.DataBindings.Add("text", Convenzione, "telefono");
            txtCellulare.DataBindings.Add("text", Convenzione, "cellulare");
            txtFax.DataBindings.Add("text", Convenzione, "fax");
            
        }

        private void LblColoreClick(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.ShowDialog();
            Convenzione.Colore = cd.Color;
            lblColore.BackColor = cd.Color;
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Convenzione.ID == 0)
            {
                if (NewConvenzione != null)
                    NewConvenzione(this, new ModifiedEventArgs() { Convenzione = this.Convenzione });
            }
            else
            {
                if (UpdConvenzione!=null)
                    UpdConvenzione(this, new ModifiedEventArgs() { Convenzione = this.Convenzione });
            }
            Close();
        }

        private void btnAbbinamenti_Click(object sender, EventArgs e)
        {
            AbbinamentiExcelStyle frm = new AbbinamentiExcelStyle();
            frm.Convenzione = this.Convenzione;
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }
    }
}
