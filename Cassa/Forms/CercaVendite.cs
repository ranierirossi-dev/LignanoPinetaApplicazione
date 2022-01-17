using Cassa.Forms.Pers;
using Repository.Anagrafiche;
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

namespace Cassa.Forms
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
            this.Icon = Properties.Resources.Ombrellone;

        }

        private void btnCerca_Click(object sender, EventArgs e)
        {

            List<Vendita> venditas = Program.ClassePerOccupazione.GetVenditePerNomeCliente(Program.PuntoVenditaSelezionato.ID, txtRicerca.Text);
            if (chkAnnoCorrente.Checked)
            {
                venditas.RemoveAll(x => x.Dal.Year != DateTime.Today.Year);
            }
            if (chkHideConvenzioni.Checked)
            {
                Convenzione convInternet = Program.ProxyProgramma.Convenzioni.Find(x => x.Insegna.ToLower() == "internet");
                venditas.RemoveAll(x => x.ConvenzioneOperatoreTuristico.ID != 0 && x.ConvenzioneOperatoreTuristico.ID!=1 && x.ConvenzioneOperatoreTuristico.ID!=convInternet.ID);
            }
            if (chkCercaNelFuturo.Checked)
            {
                venditas.RemoveAll(x => x.Al<=DateTime.Today);
            }



            lvNomi.ListaNavigazione(venditas);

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
