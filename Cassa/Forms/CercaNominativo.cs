using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Anagrafiche;

namespace Cassa.Forms
{
    public partial class CercaNominativo : Form
    {
        
        public event EventHandler<SelectedEventArgs> SelectedNominativo;
        public class SelectedEventArgs : EventArgs
        {
            public Nominativo Nominativo { get; set; }
        }        

        public CercaNominativo()
        {
            InitializeComponent();
        }

        private void RicercaNominativi_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;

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
            if (lvNomi.Items.Count == 1)
            {
                lvNomi.Select();
                lvNomi.Items[0].Selected = true;
                FireEvent(null, null);
            }
            if (lvNomi.Items.Count > 1)
            {
                lvNomi.Select();
                lvNomi.Items[0].Selected = true;
                this.AcceptButton = btnConferma;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            lvNomi.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetNominativoGenerico());
            if (lvNomi.Items.Count == 1)
            {
                lvNomi.Select();
                lvNomi.Items[0].Selected = true;
                FireEvent(null, null);
            }
        }

        private void txtRicerca_Enter(object sender, EventArgs e)
        {
            this.AcceptButton = btnCerca;
        }

        private void txtRicerca_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
