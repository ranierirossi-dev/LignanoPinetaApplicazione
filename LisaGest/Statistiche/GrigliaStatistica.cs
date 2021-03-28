using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrBeachAdmin.Statistiche
{
    public partial class GrigliaStatistica : Form
    {
        public GrigliaStatistica()
        {
            InitializeComponent();
        }

        private void dtaDal_ValueChanged(object sender, EventArgs e)
        {
            dtaAL.MinDate = dtaDal.Value;
        }

        private void btnOccGenerale_Click(object sender, EventArgs e)
        {
            griglia.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoStatistiche.GetStatisticaPerNomeStored("OccupazioneSempliceGlobale",dtaDal.Value.Date, dtaAL.Value.Date);
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            griglia.CopyToClip();
        }

        private void btnOccZone_Click(object sender, EventArgs e)
        {
            griglia.DataSource = Program.ProxyProgramma.RepositoryAttivo.RepoStatistiche.GetStatisticaPerNomeStored("OccupazioneTutteLezone", dtaDal.Value.Date, dtaAL.Value.Date);
        }
    }
}
