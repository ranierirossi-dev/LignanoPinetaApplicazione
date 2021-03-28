using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Incassi;

namespace Cassa
{
    public partial class InfoSingoloPagamento : UserControl
    {

        private Incasso incassoInterno;
        public Incasso Incasso 
        {
            get 
            {
                return incassoInterno;
            }
            set
            {
                if (value == null) return;
                incassoInterno = value;
                lblBuono.Text = Incasso.Buono.Codice;
                lblDataOra.Text = Incasso.DataRegistrazione.ToShortDateString() + " " + Incasso.DataRegistrazione.ToShortTimeString();
                lblImporto.Text = Incasso.Importo.ToString("n2");
                lblModalita.Text = Incasso.ModalitaIncasso.Descrizione;
                lblOperatore.Text = Incasso.Operatore.Nominativo;
                lblTipo.Text = Incasso.TipoIncasso.Descrizione;
            }
        }

        public InfoSingoloPagamento()
        {
            InitializeComponent();
        }

        private void InfoSingoloPagamento_Load(object sender, EventArgs e)
        {
        }

    }
}
