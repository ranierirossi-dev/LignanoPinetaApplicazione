using Repository.Pacchetti;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Cassa.FormsProgramma
{
    public partial class SelezionaPacchetto : Form
    {
        #region eventi personalizzati
        public class SelectedEventArgs : EventArgs
        {
            public Pacchetto Pacchetto { get; set; }
            public SelectedEventArgs()
            {
                Pacchetto = new Pacchetto();
            }
        }
        public event EventHandler<SelectedEventArgs> PacchettoSelezionato;
        #endregion

        public SelezionaPacchetto()
        {
            InitializeComponent();
        }

        private void SelezionaPacchetto_Load(object sender, EventArgs e)
        {
            lstPacchetti.View = View.Details;
            lstPacchetti.FullRowSelect = true;
            lstPacchetti.Columns.Clear();
            lstPacchetti.Columns.Add("Pacchetto");
            lstPacchetti.Columns.Add("Descrizione");

            foreach (Pacchetto item in Program.ProxyProgramma.Pacchetti)
            {
                ListViewItem li = new ListViewItem(item.Sigla);
                li.SubItems.Add(item.Descrizione);
                li.Tag = item;
                lstPacchetti.Items.Add(li);
            }

            lstPacchetti.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);

            lstPacchetti.MouseDoubleClick += PacchettoSelected;
        
        }

        void PacchettoSelected(object sender, MouseEventArgs e)
        {
            Pacchetto p;
            ListView lv = sender as ListView;

            p = lv.SelectedItems[0].Tag as Pacchetto;

            if (PacchettoSelezionato != null)
            {
                PacchettoSelezionato(this, new SelectedEventArgs() { Pacchetto = p });
            }
            Close();
        }

        private void lstPacchetti_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }

        private void lstPacchetti_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
