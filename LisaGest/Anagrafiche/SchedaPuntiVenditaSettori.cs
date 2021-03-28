using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Anagrafiche;
using Repository.Mappa;
using Repository.Proxy;

namespace DrBeachAdmin.Anagrafiche
{
    public partial class SchedaPuntiVenditaSettori : Form
    {
        public PuntoVendita PuntoVendita { get; set; }

        public SchedaPuntiVenditaSettori()
        {
            InitializeComponent();
        }

        private void SchedaPuntiVenditaSettori_Load(object sender, EventArgs e)
        {

            lblPuntoVendita.Text = PuntoVendita.Insegna;

            List<Zona> zone = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetZone();
            List<Settore> settori = new List<Settore>();

            foreach (Zona z in zone)
	        {
                settori.AddRange(z.Settori);
	        }
            lvSettori.ListaNavigazione(settori);

            // spunta di quelli attivi
            foreach (ListViewItem item in lvSettori.Items)
            {
                Settore s = item.Tag as Settore;
                if (PuntoVendita.Settori.Contains(s))
                {
                    item.Checked = true;
                }
            }
            lvSettori.ItemChecked += LvSettoriItemChecked;
        }

        private void LvSettoriItemChecked(object sender, ItemCheckedEventArgs e)
        {
            PuntoVenditaSettore pvs = new PuntoVenditaSettore();
            pvs.PuntoVendita = PuntoVendita;
            pvs.Settore = e.Item.Tag as Settore;

            if (e.Item.Checked)
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Save(pvs);
                PuntoVendita.Settori.Add(e.Item.Tag as Settore);
            }
            else
            {
                Program.ProxyProgramma.RepositoryAttivo.RepoMappa.Delete(pvs);
                PuntoVendita.Settori.Remove(e.Item.Tag as Settore);
            }
        }

    
    
    }
}
