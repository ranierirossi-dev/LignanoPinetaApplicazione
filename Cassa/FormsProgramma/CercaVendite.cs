using Cassa.FormsProgramma.LsgModifiche;
using Repository.Occupazione;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cassa.FormsProgramma
{
    public partial class CercaVendite : Form
    {


        #region eventi personalizzati
        public class RicercaEventArgs : EventArgs
        {
            public Vendita Vendita { get; set; }
            public RicercaEventArgs()
            {
                Vendita = new Vendita();
            }
        }
        public event EventHandler<RicercaEventArgs> VenditaIspezionata;

        public event EventHandler<RicercaEventArgs> VenditaSelezionata;

        public event EventHandler<EventArgs> RicercaChiusa;

        #endregion


        public CercaVendite()
        {
            InitializeComponent();
        }

        private void CercaVendite_Load(object sender, EventArgs e)
        {

        }

        private void btnCerca_Click(object sender, EventArgs e)
        {
            
            lvNomi.ListaNavigazione(Program.ClassePerOccupazione.GetVenditePerNomeCliente(Program.PuntoVenditaSelezionato.ID, txtRicerca.Text));

        }

        private void btnConferma_Click(object sender, EventArgs e)
        {
            VisualizzaInfo();
        }


        private void VisualizzaInfo()
        {
            if (lvNomi.SelectedItems.Count == 0) return;
            VenditaSelezionata?.Invoke(this, new RicercaEventArgs() { Vendita = (lvNomi.SelectedItems[0].Tag as Vendita) });
        }

        private void lvNomi_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            VisualizzaInfo();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lvNomi.CopyToClipboard();
        }

        private void lvNomi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvNomi.SelectedItems.Count>0)
                VenditaIspezionata?.Invoke(this, new RicercaEventArgs() { Vendita = (lvNomi.SelectedItems[0].Tag as Vendita) });
        }

        private void btnEsci_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CercaVendite_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason== CloseReason.UserClosing)
                RicercaChiusa?.Invoke(this, null);
        }
    }
}
