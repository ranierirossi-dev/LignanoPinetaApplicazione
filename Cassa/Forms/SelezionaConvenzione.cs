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

namespace Cassa.Forms
{
    public partial class SelezionaConvenzione : Form
    {

        #region eventi personalizzati
        public class SelectedEventArgs : EventArgs
        {
            public Convenzione Convenzione { get; set; }
            public SelectedEventArgs()
            {
                Convenzione = new Convenzione();
            }
        }
        public event EventHandler<SelectedEventArgs> ConvenzioneSelezionata;
        #endregion



        public SelezionaConvenzione()
        {
            InitializeComponent();
        }

        private void SelezionaConvenzione_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;
            CaricaConvenzioni();
            lvConvenzione.MouseDoubleClick += ConvenzioneSelected;
        }

        private void CaricaConvenzioni()
        {
            var elenco = Program.ProxyProgramma.Convenzioni.Where(x=> x.Insegna.IndexOf(txtRicerca.Text, StringComparison.OrdinalIgnoreCase) >=0).ToList();
            lvConvenzione.ListaNavigazione(elenco);

        }

        private void lvConvenzione_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        void ConvenzioneSelected(object sender, MouseEventArgs e)
        {
            Convenzione p;
            ListView lv = sender as ListView;

            p = lv.SelectedItems[0].Tag as Convenzione;

            if (ConvenzioneSelezionata != null)
            {
                ConvenzioneSelezionata(this, new SelectedEventArgs() { Convenzione = p });
            }
            Close();
        }

        private void txtRicerca_TextChanged(object sender, EventArgs e)
        {
            CaricaConvenzioni();
        }



    }
}
