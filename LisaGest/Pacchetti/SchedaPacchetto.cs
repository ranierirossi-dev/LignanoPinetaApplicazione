using Repository.Pacchetti;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DrBeachAdmin.Pacchetti
{
    public partial class SchedaPacchetto : Form
    {
        public Pacchetto Pacchetto { get; set; }

        public event EventHandler<ModifiedEventArgs> UpdPacchetto;
        public event EventHandler<ModifiedEventArgs> NewPacchetto;
        public class ModifiedEventArgs : EventArgs
        {
            public Pacchetto Pacchetto { get; set; }
        }
        public SchedaPacchetto()
        {
            InitializeComponent();
            List<Iva> iva = Program.ProxyProgramma.RepositoryAttivo.RepoPacchetti.GetTabellaIva();
            cboIva.DisplayMember = "descrizione";
            cboIva.ValueMember = "id";
            cboIva.DataSource = iva;
        }

        private void SchedaPacchetto_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Pacchetto, "ID");
            txtSigla.DataBindings.Add("text", Pacchetto, "sigla");
            txtDescrizione.DataBindings.Add("text", Pacchetto, "descrizione");
            txtDescrizioneEstesa.DataBindings.Add("text", Pacchetto, "descrizioneestesa");

            chkIsProdotto.DataBindings.Add("checked", Pacchetto, "isprodotto");
            chkIsAccessorio.DataBindings.Add("checked", Pacchetto, "isaccessorio");
            chkIsExtra.DataBindings.Add("checked", Pacchetto, "isextra");

            chkRichiediPeriodo.DataBindings.Add("checked", Pacchetto, "richiediperiodo");

            numReparto.DataBindings.Add("text", Pacchetto, "repartofiscale");
            cboIva.DataBindings.Add("selecteditem", Pacchetto, "iva");
            lblColore.DataBindings.Add("backcolor", Pacchetto, "colore");

            // per ovviare al problema del databinding
            if (cboIva.Items.Count != 0)
            {
                if (Pacchetto.Iva.ID == 0)
                    Pacchetto.Iva = (cboIva.SelectedItem as Iva);
            }
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            if (Pacchetto.ID == 0)
            {
                if (NewPacchetto != null)
                    NewPacchetto(this, new ModifiedEventArgs() { Pacchetto = this.Pacchetto });
            }
            else
            {
                if (UpdPacchetto != null)
                    UpdPacchetto(this, new ModifiedEventArgs() { Pacchetto = this.Pacchetto });
            }
            Close();
        }

        private void lblColore_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.ShowDialog();
            Pacchetto.Colore = cd.Color;
            lblColore.BackColor = cd.Color;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
