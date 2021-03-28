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
    public partial class SchedaNominativo : Form
    {
        public Nominativo Nominativo { get; set; }


        public event EventHandler<ModifiedEventArgs> UpdNominativo;
        public event EventHandler<ModifiedEventArgs> NewNominativo;
        public class ModifiedEventArgs : EventArgs
        {
            public Nominativo Nominativo { get; set; }
        }
        public SchedaNominativo()
        {
            InitializeComponent();
        }

        private void SchedaNominativo_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Nominativo, "id");
            txtDataRegistrazione.DataBindings.Add("text", Nominativo, "dataregistrazione");
            txtTitolo.DataBindings.Add("text", Nominativo, "titolo");
            txtCognome.DataBindings.Add("text", Nominativo, "cognome");
            txtNome.DataBindings.Add("text", Nominativo, "nome");
            txtIndirizzo.DataBindings.Add("text", Nominativo, "indirizzo");
            txtCap.DataBindings.Add("text", Nominativo, "cap");
            txtLocalita.DataBindings.Add("text", Nominativo, "localita");
            txtProvincia.DataBindings.Add("text", Nominativo, "provincia");
            txtStato.DataBindings.Add("text", Nominativo, "stato");
            txtCf.DataBindings.Add("text", Nominativo, "codicefiscale");
            txtPi.DataBindings.Add("text", Nominativo, "partitaiva");
            txtEmail1.DataBindings.Add("text", Nominativo, "email1");
            txtEmail2.DataBindings.Add("text", Nominativo, "email2");
            txtTelefono.DataBindings.Add("text", Nominativo, "telefono");
            txtCellulare.DataBindings.Add("text", Nominativo, "cellulare");
            txtFax.DataBindings.Add("text", Nominativo, "fax");
            dtaDataNascita.DataBindings.Add("value", Nominativo, "datanascita");
            txtLuogoNascita.DataBindings.Add("text", Nominativo, "localitanascita");

            chkDisabilita.DataBindings.Add("checked", Nominativo, "disabile");
            chkForzeOrdine.DataBindings.Add("checked", Nominativo, "forzeordine");
            
            txtRifDisabilita.DataBindings.Add("text", Nominativo, "RiferimentoDisabilita");
            txtRifForzeOrdine.DataBindings.Add("text", Nominativo, "RiferimentoForzeOrdine");


            chkPrivacy.DataBindings.Add("checked", Nominativo, "privacy");
            dtaDataAccettazione.DataBindings.Add("text", Nominativo, "dataaccettazione");
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Nominativo.ID == 0)
            {
                if (NewNominativo != null)
                    NewNominativo(this, new ModifiedEventArgs() { Nominativo = this.Nominativo });
            }
            else
            {
                if (UpdNominativo!=null)
                    UpdNominativo(this, new ModifiedEventArgs() { Nominativo = this.Nominativo });
            }
            Close();
        }
    }
}
