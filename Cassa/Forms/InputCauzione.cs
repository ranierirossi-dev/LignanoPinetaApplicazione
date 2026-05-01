using System;
using System.Windows.Forms;

namespace Cassa.Forms
{
    public partial class InputCauzione : Form
    {
        public decimal Importo { get; private set; }

        public InputCauzione() : this(0m, "Registra cauzione")
        {
        }

        public InputCauzione(decimal valoreIniziale, string titolo)
        {
            InitializeComponent();
            this.Text = titolo;
            numImporto.Value = Math.Min(numImporto.Maximum, Math.Max(numImporto.Minimum, valoreIniziale));
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (numImporto.Value <= 0)
            {
                MessageBox.Show(this, "Importo non valido.", "Cauzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Importo = numImporto.Value;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void InputCauzione_Shown(object sender, EventArgs e)
        {
            numImporto.Select(0, numImporto.Value.ToString().Length);
            numImporto.Focus();
        }
    }
}
