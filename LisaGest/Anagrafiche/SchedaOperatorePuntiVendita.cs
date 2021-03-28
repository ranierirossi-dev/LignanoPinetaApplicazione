using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Anagrafiche;
using Repository.Proxy;
namespace DrBeachAdmin.Anagrafiche
{
    public partial class SchedaOperatorePuntiVendita : Form
    {
        public Operatore Operatore;

        public SchedaOperatorePuntiVendita()
        {
            InitializeComponent();
        }

        private void SchedaOperatorePuntiVendita_Load(object sender, EventArgs e)
        {
            lblOperatore.Text = Operatore.Nominativo;
            lvPuntiVendita.ListaNavigazione(Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetPuntivendita());

            // spunta di quelli attivi
            foreach (ListViewItem item in lvPuntiVendita.Items)
            {
                PuntoVendita s = item.Tag as PuntoVendita;
                if (Operatore.PuntiVendita.Contains(s))
                {
                    item.Checked = true;
                }
            }
            lvPuntiVendita.ItemChecked += LvSettoriItemChecked;
        }

        private void LvSettoriItemChecked(object sender, ItemCheckedEventArgs e)
        {
            OperatorePuntoVendita pvs = new OperatorePuntoVendita();
            pvs.Operatore = Operatore;
            pvs.PuntoVendita = e.Item.Tag as PuntoVendita;
            if (e.Item.Checked)
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoAna.Save(pvs);
                Operatore.PuntiVendita.Add(e.Item.Tag as PuntoVendita);
            }
            else
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoAna.Delete(pvs);
                Operatore.PuntiVendita.Remove(e.Item.Tag as PuntoVendita);
            }
        }

    }
}
