using System;
using System.Linq;
using System.Windows.Forms;
using Repository.Incassi;

namespace Cassa.FormsProgramma
{
    public partial class EditIncasso : Form
    {
        public class EditEventArgs : EventArgs
        {
            public Incasso Incasso;

            public EditEventArgs()
            {
                Incasso = new Incasso();
            }
        }

        public event EventHandler<EditEventArgs> Edit;

        private Incasso mIncasso;
        public Incasso Incasso 
        { 
            get
            { 
                return mIncasso;
            }
            set
            {
                mIncasso = value;
                dtaData.Value = Incasso.Data;
                numImporto.Value = Incasso.Importo;
                cboModalita.SelectedItem = Incasso.ModalitaIncasso;
            }
        }
        public EditIncasso()
        {
            InitializeComponent();
            InizializzaForm();
        }
        private void InizializzaForm()
        {
            cboModalita.DataSource = Program.ProxyProgramma.ModalitaIncasso;
            cboModalita.DisplayMember = "Descrizione";
        }
        private void EditIncasso_Load(object sender, EventArgs e)
        {

        }
        private void BtnOkClick(object sender, EventArgs e)
        {
            Incasso.Data = dtaData.Value;
            Incasso.ModalitaIncasso = cboModalita.SelectedItem as ModalitaIncasso;
            Incasso.Importo = numImporto.Value;
            if (Edit != null)
            {
                Edit(this, new EditEventArgs() { Incasso = this.Incasso });
            }
            Close();
        }
        private void BtnCancelClick(object sender, EventArgs e)
        {
            Close();
        }
    }
}
