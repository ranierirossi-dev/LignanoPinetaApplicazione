using Repository.ManagerArchivi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cassa.FormsProgramma
{
    public partial class Chiusura : Form
    {
        public Chiusura()
        {
            InitializeComponent();
        }

        private void Chiusura_Load(object sender, EventArgs e)
        {


        }

        void pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

        }

        private void btnStampa_Click(object sender, EventArgs e)
        {
            listViewPrinter p = new listViewPrinter(listView1, new Point(15, 15), false, false, "Chiusura " + Stampa.StampaBolletta.TraduciUfficio(Program.PuntoVenditaSelezionato.Insegna) + " del " + lblData.Text);
            p.print();
        }
    }
}
