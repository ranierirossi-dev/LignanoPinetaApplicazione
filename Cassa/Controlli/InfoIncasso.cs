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
    public partial class InfoIncasso : UserControl
    {

        public bool GiaSottoscritto = false;

        public class IncassoEventArgs : EventArgs
        {
            public Incasso Incasso;

            public IncassoEventArgs()
            {
                Incasso = new Incasso();
            }
        }

        public event EventHandler<IncassoEventArgs> DeleteRequest;
        public event EventHandler<IncassoEventArgs> EditRequest;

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
                lblTipo.Text = Incasso.TipoOperazione + " " + Incasso.TipoIncasso.Descrizione + " (" + Incasso.ID.ToString() + ")"; 
                //lblTipo.Text = Incasso.TipoIncasso.Descrizione + " (" + Incasso.ID.ToString() + ")";
                lblDataOra.Text = Incasso.DataRegistrazione.ToShortDateString() + " " + Incasso.DataRegistrazione.ToShortTimeString();
                lblImporto.Text = Incasso.Importo.ToString("n2");
                lblModalita.Text = Incasso.ModalitaIncasso.Descrizione;
                lblOperatore.Text = Incasso.Operatore.Nominativo;
            }
        }


        public bool EventoDeleteGiaIstanziato
        {
            get 
            {
                return (DeleteRequest != null);
            }
        }

        public bool EventoEditGiaIstanziato
        {
            get
            {
                return (EditRequest != null);
            }
        }

        public InfoIncasso()
        {
            InitializeComponent();
        }

        private void lblOperatore_Click(object sender, EventArgs e)
        {

        }

        private void lblImporto_Click(object sender, EventArgs e)
        {
            // EditRequest?.Invoke(this, new IncassoEventArgs() { Incasso = Incasso });
        }

        private void lblTipo_Click(object sender, EventArgs e)
        {

        }
    }
}
