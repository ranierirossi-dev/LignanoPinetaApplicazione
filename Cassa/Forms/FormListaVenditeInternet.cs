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
    public partial class FormListaVenditeInternet : Form
    {
        public FormListaVenditeInternet()
        {
            InitializeComponent();
        }

        private void CaricaDati()
        {
            lv.Items.Clear();
            List<VenditeInternetDaStampare> lista = Program.ClassePerOccupazione.GetVenditeInternetDaStampare();
            lista.RemoveAll(x => x.IDSettore != Program.SettoreAttivo.ID);
            lv.ListaNavigazione(lista);
        }

        private void FormListaVenditeInternet_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;
            CaricaDati();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in lv.SelectedItems)
            {
                VenditeInternetDaStampare v = item.Tag as VenditeInternetDaStampare;
                Stampa.StampaBolletta.StampaScontrinoInternet(v.IDVendita);
                Program.ClassePerOccupazione.ImpostaVenditaInternetStampata(v.IDVendita);
            }
            CaricaDati();
        }
    }
}
