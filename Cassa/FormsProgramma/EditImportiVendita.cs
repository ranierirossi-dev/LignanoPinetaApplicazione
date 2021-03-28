using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Repository.Occupazione;

namespace Cassa.FormsProgramma
{
    public partial class EditImportiVendita : Form
    {
        public class EditEventArgs : EventArgs
        {
            public Vendita Vendita;

            public EditEventArgs()
            {
                Vendita = new Vendita();
            }
        }

        public event EventHandler<EditEventArgs> Edit;


        private Vendita mVendita;
        public Vendita Vendita
        {
            get
            {
                return mVendita;
            }
            set
            {
                mVendita = value;
                numImportoVendita.Value = Vendita.TariffaRilevata;
                numImportoSupplementi.Value = 0;
                numImportoSconto.Value = Vendita.Sconto;
            }
        }


        public EditImportiVendita()
        {
            InitializeComponent();
        }

        private void EditImportiVendita_Load(object sender, EventArgs e)
        {

        }

        private void BtnOkClick(object sender, EventArgs e)
        {
            Vendita.TariffaRilevata = numImportoVendita.Value;
            Vendita.Sconto = numImportoSconto.Value;
            
            if (Edit != null)
            {
                Edit(this, new EditEventArgs() { Vendita = this.Vendita });
            }
            Close();

        }
    }
}
