using Cassa.Forms.Pers;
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
    public partial class UnioneVendite : Form
    {
        public UnioneVendite()
        {
            InitializeComponent();
        }

        private void btnEscape_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnDo_Click(object sender, EventArgs e)
        {
            try
            {
                Vendita v1 = Program.ClassePerOccupazione.GetSingolaVendita((int)numV1.Value);
                Vendita v2 = Program.ClassePerOccupazione.GetSingolaVendita((int)numV2.Value);
                Program.ClassePerOccupazione.UnioneVendite(v2.ID, v1.ID, Program.OperatoreAttivo.ID);
                MessageBox.Show("Unione delle vendite effettuata!", "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EditVendita formInformazioni = new EditVendita();
                formInformazioni.VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(v1.ID);
                formInformazioni.TipoOperazione = "Edit";
                formInformazioni.Owner = this;
                formInformazioni.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Si è verificato un errore eseguendo l'operazione\n" + ex.Message, "DR - Beach", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UnioneVendite_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;

        }
    }
}
