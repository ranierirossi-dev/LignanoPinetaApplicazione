using Repository.Anagrafiche;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Cassa.Forms
{
    public partial class SchedaNominativo : Form
    {
        [Bindable(true, BindingDirection.TwoWay)]
        private Nominativo nominativo = new Nominativo();
        public Nominativo Nominativo 
        {
            get {

                nominativo.ID = int.Parse(this.txtId.Text);
                nominativo.Titolo = this.txtTitolo.Text;
                nominativo.Cognome =this.txtCognome.Text;
                nominativo.Nome=this.txtNome.Text;
                nominativo.Indirizzo = this.txtIndirizzo.Text;
                nominativo.Cap = this.txtCap.Text;
                nominativo.Localita = this.txtLocalita.Text;
                nominativo.Provincia = this.txtProvincia.Text;
                nominativo.Stato = this.txtStato.Text;
                nominativo.CodiceFiscale = this.txtCf.Text;
                nominativo.PartitaIva = this.txtPi.Text;
                nominativo.Email1= this.txtEmail1.Text;
                nominativo.Email2 = this.txtEmail2.Text;
                nominativo.Telefono = this.txtTelefono.Text;
                nominativo.Cellulare = this.txtCellulare.Text;
                nominativo.Fax = this.txtFax.Text;
                nominativo.DataNascita = this.dtaDataNascita.Value;
                nominativo.LocalitaNascita = this.txtLuogoNascita.Text;
                nominativo.Disabile = this.chkDisabilita.Checked;
                nominativo.ForzeOrdine = this.chkForzeOrdine.Checked;
                nominativo.RiferimentoDisabilita = this.txtRifDisabilita.Text;
                nominativo.RiferimentoForzeOrdine = this.txtRifForzeOrdine.Text;
                nominativo.Privacy = this.chkPrivacy.Checked;
                nominativo.DataAccettazione = this.dtaDataAccettazione.Value;




                return nominativo; 
            }
            set { 
                nominativo = value;


                this.txtId.Text = nominativo.ID.ToString();
                this.txtDataRegistrazione.Text = nominativo.DataRegistrazione.ToShortDateString();
                this.txtTitolo.Text = nominativo.Titolo;
                this.txtCognome.Text = nominativo.Cognome;
                this.txtNome.Text = nominativo.Nome;
                this.txtIndirizzo.Text = nominativo.Indirizzo;
                this.txtCap.Text = nominativo.Cap;
                this.txtLocalita.Text = nominativo.Localita;
                this.txtProvincia.Text = nominativo.Provincia;
                this.txtStato.Text = nominativo.Stato;
                this.txtCf.Text = nominativo.CodiceFiscale;
                this.txtPi.Text = nominativo.PartitaIva;
                this.txtEmail1.Text = nominativo.Email1;
                this.txtEmail2.Text = nominativo.Email2;
                this.txtTelefono.Text = nominativo.Telefono;
                this.txtCellulare.Text = nominativo.Cellulare;
                this.txtFax.Text = nominativo.Fax;
                this.dtaDataNascita.Value = nominativo.DataNascita;
                this.txtLuogoNascita.Text = nominativo.LocalitaNascita;
                this.chkDisabilita.Checked = nominativo.Disabile;
                this.chkForzeOrdine.Checked = nominativo.ForzeOrdine;
                this.txtRifDisabilita.Text = nominativo.RiferimentoDisabilita;
                this.txtRifForzeOrdine.Text = nominativo.RiferimentoForzeOrdine;
                this.chkPrivacy.Checked = nominativo.Privacy;
                this.dtaDataAccettazione.Text = nominativo.DataAccettazione.ToShortDateString();

            }

        }

        public event EventHandler<ModifiedEventArgs> UpdNominativo;
        public event EventHandler<ModifiedEventArgs> NewNominativo;
        public class ModifiedEventArgs : EventArgs
        {
            public Nominativo Nominativo { get; set; }
        }
        public SchedaNominativo()
        {
            InitializeComponent();
        }

        private void SchedaNominativo_Load(object sender, EventArgs e)
        {
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            Nominativo n = this.Nominativo;
            bool isNuovo = (n.ID == 1 || n.ID == 0);

            if (!string.IsNullOrWhiteSpace(n.Email1))
            {
                Nominativo esistente = Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetNominativoByEmail(n.Email1);
                if (esistente != null && esistente.ID != n.ID)
                {
                    MessageBox.Show(this,
                        string.Format("L'email '{0}' è già utilizzata da {1} {2} (id={3}).\r\nNon è possibile salvare il nominativo con la stessa email.",
                                      n.Email1.Trim(), esistente.Cognome, esistente.Nome, esistente.ID),
                        "Email duplicata",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail1.Focus();
                    txtEmail1.SelectAll();
                    return;
                }
            }

            if (isNuovo)
            {
                NewNominativo?.Invoke(this, new ModifiedEventArgs() { Nominativo = n });
            }
            else
            {
                UpdNominativo?.Invoke(this, new ModifiedEventArgs() { Nominativo = n });
            }
            Close();
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNome_Leave(object sender, EventArgs e)
        {
            List<Nominativo> nominativos = Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetNominativi(txtCognome.Text + " " + txtNome.Text);
            if (nominativos.Count >= 1)
            {
                this.Nominativo = nominativos[0];
            }
            else
            {
                this.Nominativo = new Nominativo() { Cognome = txtCognome.Text, Nome = txtNome.Text };
            }
        }

        private void txtCognome_Leave(object sender, EventArgs e)
        {
            List<Nominativo> nominativos = Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetNominativi(txtCognome.Text + " " + txtNome.Text);
            if (nominativos.Count == 1)
            {
                this.Nominativo = nominativos[0];
            }
            //if (nominativos.Count > 1)
            //{
            //    this.Nominativo = nominativos[0];
            //}

        }
    }
}
