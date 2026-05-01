using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Occupazione;

namespace Cassa
{
    public partial class ImportiVendita : UserControl
    {

        public event EventHandler<EventArgs> RichiamaConvenzione;

        private Vendita Interna = new Vendita();
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Vendita Vendita
        {
            get
            {
                return Interna;
            }
            set
            {
                if (value == null) return;
                Interna = value;
                if (Interna.Dettagli.Count > 0)
                    lblID.Text = Interna.ID.ToString() + "-" + Interna.Dettagli.Min(x => x.Dal).Year.ToString();
                else
                    lblID.Text = Interna.ID.ToString();


                lblDataCreazione.Text = Interna.DataCreazione.ToString("dd/MM/yyyy HH:mm");
                lblOperatore.Text = Interna.OperatoreCassa.Nominativo;

                lblConvenzione.Text = Interna.ConvenzioneOperatoreTuristico.Insegna;


                lblTotaleProdotti.Text = Interna.TotaleLordoProdotto.ToString("n2");
                lblTotaleExtra.Text = Interna.TotaleLordoExtra.ToString("n2");
                lblTotaleAccessori.Text = Interna.TotaleLordoAccessori.ToString("n2");

                lblTotaleLordo.Text = Interna.TotaleLordo.ToString("n2");

                lblTotaleSconti.Text = Interna.TotaleSconti.ToString("n2");
                lblTotalePagamenti.Text = Interna.TotaleIncassi.ToString("n2");
                lblTotaleDaPagare.Text = Interna.TotaleDaPagare.ToString("n2");
            }

        }
        
        public ImportiVendita()
        {
            InitializeComponent();
        }

        private void ImportiVendita_Load(object sender, EventArgs e)
        {
            
            ToolTip toolTip = new ToolTip() { ToolTipTitle = "DR - Beach", ToolTipIcon = ToolTipIcon.Info, IsBalloon=true };

            toolTip.SetToolTip(lblConvenzione, "Cliccare qui per cambiare la convenzione associata...");
            
        }

        private void LblConvenzione_Click(object sender, EventArgs e)
        {
            RichiamaConvenzione?.Invoke(this, e);
        }
    }
}
