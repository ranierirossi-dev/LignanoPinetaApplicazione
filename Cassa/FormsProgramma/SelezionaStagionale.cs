using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Repository.Listini;
using Repository.Pacchetti;

namespace Cassa.FormsProgramma
{
    public partial class SelezionaStagionale : Form
    {
        #region eventi personalizzati
        public class SelectedEventArgs : EventArgs
        {
            public Tariffa Tariffa { get; set; }
            public SelectedEventArgs()
            {
                Tariffa = new Tariffa();
            }
        }
        public event EventHandler<SelectedEventArgs> TariffaSelezionata;
        #endregion


        public int Anno { get; set; }
        //public Listino Listino { get; set; }
        public Pacchetto Pacchetto { get; set; }
        public Posizione Posizione { get; set; }

        public SelezionaStagionale()
        {
            InitializeComponent();
        }

        private void SelezionaStagionale_Load(object sender, EventArgs e)
        {
            lstPacchetti.View = View.Details;
            lstPacchetti.FullRowSelect = true;
            lstPacchetti.Columns.Clear();
            lstPacchetti.Columns.Add("Descrizione");
            lstPacchetti.Columns.Add("Importo");

            foreach (Tariffa item in Program.ProxyProgramma.Tariffe.Where(x => x.Stagionalita.Stagionale && x.Pacchetto.Equals(Pacchetto) && x.Posizione.Equals(Posizione) && x.Listino.Equals(Program.ListinoInUso)))
            {
                ListViewItem li = new ListViewItem(item.Stagionalita.Descrizione);
                li.SubItems.Add(item.Importo.ToString("n2"));
                li.Tag = item;
                lstPacchetti.Items.Add(li);
            }

            lstPacchetti.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);

            lstPacchetti.MouseDoubleClick += PacchettoSelected;
        
        }
        void PacchettoSelected(object sender, MouseEventArgs e)
        {
            Tariffa p;
            ListView lv = sender as ListView;

            p = lv.SelectedItems[0].Tag as Tariffa;

            if (TariffaSelezionata != null)
            {
                TariffaSelezionata(this, new SelectedEventArgs() { Tariffa = p });
            }
            Close();
        }
    }
}
