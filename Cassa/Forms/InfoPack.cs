using Cassa.Eventi;
using Repository.Incassi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cassa.Forms
{
    public partial class InfoPack : Form
    {
        
        public event EventHandler<PackEventArgs> VendiPack;

        private Pack mPackToInfo= new Pack();
        public Pack PackToInfo 
        {
            get
            {
                return mPackToInfo;
            }
            set
            {
                lblCodice.Text = value.Codice;
                lblCosto.Text = value.Costo.ToString("N2");
                lblIngressi.Text = value.Ingressi.ToString("0");
                lblDataVendita.Text = value.DataVendita.ToString("dd/MM/yyyy HH:mm:ss") ;
                lblUsati.Text = value.Usati.ToString("0");
                lblVenduto.Text = value.Venduto ? "Si" : "No";
                mPackToInfo = value;
            }
        }

        public InfoPack()
        {
            InitializeComponent();
        }

        private void InfoPack_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;

        }

        private void btnVendita_Click(object sender, EventArgs e)
        {
            if (!PackToInfo.Venduto)
            {
                VendiPack?.Invoke(this, new PackEventArgs() { PackOriginal = PackToInfo, PackToSell = PackToInfo });
                Close();
            }
        }
    }
}
