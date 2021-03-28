using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Anagrafiche;

namespace Cassa.FormsProgramma
{
    public partial class RicercaNominativi : Form
    {
        
        public event EventHandler<SelectedEventArgs> SelectedNominativo;
        public class SelectedEventArgs : EventArgs
        {
            public Nominativo Nominativo { get; set; }
        }        

        public RicercaNominativi()
        {
            InitializeComponent();
        }

        private void RicercaNominativi_Load(object sender, EventArgs e)
        {

        }

        private void BtnConfermaClick(object sender, EventArgs e)
        {
            FireEvent(null, null);
        }

        private void lvNomi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lvNomi_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            FireEvent(null, null);
        }

        private void FireEvent(object sender, EventArgs e)
        {
            if (SelectedNominativo != null)
                if (lvNomi.SelectedItems.Count > 0)
                { 
                    SelectedNominativo(this, new SelectedEventArgs() { Nominativo = lvNomi.SelectedItems[0].Tag as Nominativo });
                    Close();
                }
        
        }

        private void BtnCercaClick(object sender, EventArgs e)
        {
            lvNomi.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetNominativi(txtRicerca.Text));
        }
    }
}
