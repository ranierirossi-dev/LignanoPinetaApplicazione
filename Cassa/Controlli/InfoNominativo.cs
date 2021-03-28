using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Cassa.Forms;
using Repository.Anagrafiche;

namespace Cassa
{
    public partial class InfoNominativo : UserControl
    {

        public Nominativo NominativoGenerico;


        public bool EventoSelectedGiaIstanziato
        {
            get
            {
                return (SelectedNominativo != null);
            }
        }

        public class SelectedNominativoEventArgs : EventArgs
        {
            public Nominativo Nominativo { get; set; }
        }
        public event EventHandler<SelectedNominativoEventArgs> SelectedNominativo;

        Nominativo nominativoInterno = new Nominativo();
        public Nominativo NominativoCliente 
        {
            get { return nominativoInterno; }
            set
            {
                nominativoInterno = value;
                if (NominativoCliente != null)
                {
                    lblNominativo.Text = NominativoCliente.NominativoCompleto;
                    lblTelefono.Text = NominativoCliente.Cellulare + " " + NominativoCliente.Telefono + " " + NominativoCliente.Fax;
                    lblEmail.Text = NominativoCliente.Email1 + " " + NominativoCliente.Email2;
                    //chkDisabilita.Checked = NominativoCliente.Disabile;
                    //chkForze.Checked = NominativoCliente.ForzeOrdine;


                    SelectedNominativo?.Invoke(this, new SelectedNominativoEventArgs() { Nominativo = NominativoCliente });

                }
                else
                {
                    lblNominativo.Text = "";
                    lblTelefono.Text = "";
                    lblEmail.Text = "";
                    //chkDisabilita.Checked = false;
                    //chkForze.Checked = false;
                }
            }
        }

        public InfoNominativo()
        {
            InitializeComponent();
        }

        private void InfoNominativo_Load(object sender, EventArgs e)
        {

        }

        #region gestione nominativo
        public void NewNominativo()
        {
            SchedaNominativo frm = new SchedaNominativo
            {
                Nominativo = new Nominativo()
            };
            frm.NewNominativo += FrmNewNominativo;
            frm.UpdNominativo += Frm_UpdNominativo;
            frm.Show();
        }

        private void Frm_UpdNominativo(object sender, SchedaNominativo.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoAna.Save(e.Nominativo);
            NominativoCliente = e.Nominativo;
        }

        void FrmNewNominativo(object sender, SchedaNominativo.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoAna.Save(e.Nominativo);
            NominativoCliente = e.Nominativo;
        }
        private void BtnAddClick(object sender, EventArgs e)
        {
            
        }

        public void EditNominativo()
        {
            SchedaNominativo frm = new SchedaNominativo
            {
                MdiParent = this.ParentForm.ParentForm,
                Nominativo = NominativoCliente
            };
            frm.UpdNominativo += FrmUpdNominativo;
            frm.Show();
        }
        void FrmUpdNominativo(object sender, SchedaNominativo.ModifiedEventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoAna.Save(e.Nominativo);
            NominativoCliente = e.Nominativo;
        }

        public void FindNominativo()
        {
            CercaNominativo frm = new CercaNominativo();
            frm.MdiParent = this.ParentForm.ParentForm;
            frm.SelectedNominativo += FrmFoundNominativo;
            frm.Show();
        }
        void FrmFoundNominativo(object sender, CercaNominativo.SelectedEventArgs e)
        {
            NominativoCliente = e.Nominativo;
        }
        private void BtnCercaClick(object sender, EventArgs e)
        {
        }

        private void Button1Click(object sender, EventArgs e)
        {
        }


        #endregion

        private void tsbtnFind_Click(object sender, EventArgs e)
        {
            FindNominativo();

        }

        private void tsbtnNew_Click(object sender, EventArgs e)
        {
            NewNominativo();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (NominativoCliente == null) return;
            if (NominativoCliente.ID != 0)
                EditNominativo();

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            NominativoCliente = NominativoGenerico;
        }
    }
}
