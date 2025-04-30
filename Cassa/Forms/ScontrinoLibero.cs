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
    public partial class ScontrinoLibero : Form
    {
        public ScontrinoLibero()
        {
            InitializeComponent();
        }

        private void btnStampa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confermi la stampa dello scontrino?", "Dr-Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            { return; }
            Stampa.StampaBolletta.StampaScontrinoLibero(txtDescrizione.Text, Convert.ToInt32(numReparto.Value), Convert.ToSingle(txtImporto.Text),2);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confermi la stampa dello scontrino?", "Dr-Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            { return; }
            Stampa.StampaBolletta.StampaScontrinoLibero(txtDescrizione.Text, Convert.ToInt32(numReparto.Value), Convert.ToSingle(txtImporto.Text), 1);
        }
    }
}
