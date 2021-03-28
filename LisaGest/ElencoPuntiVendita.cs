using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Repository.Anagrafiche;

namespace DrBeachAdmin
{
    public partial class ElencoPuntiVendita : Form
    {
        public class SelectedPuntoVendita : EventArgs
        {
            public PuntoVendita Punto { get; set; }
            public DateTime Data { get; set; }
        }
        
        public event EventHandler<SelectedPuntoVendita> SelPunto;

        public ElencoPuntiVendita()
        {
            InitializeComponent();
        }

        private void ElencoPuntiVendita_Load(object sender, EventArgs e)
        {
            listView1.ListaNavigazione(Program.ProxyProgramma.PuntiVendita);
        }

        private void btnConferma_Click(object sender, EventArgs e)
        {
            if (SelPunto != null)
            {
                SelPunto(this, new SelectedPuntoVendita() { Punto = listView1.SelectedItems[0].Tag as PuntoVendita, Data = dtaStampa.Value.Date });
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                btnConferma_Click(this, EventArgs.Empty);
            }
        }
    }
}
