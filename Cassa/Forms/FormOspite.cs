using Repository.ManagerArchivi;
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
    public partial class FormOspite : Form
    {
        private Ospite mOspite;
        public Ospite ospite 
        {
            get { 
                return mOspite; 
            }
            set { 
                mOspite = value;
                dtaDal.Value = mOspite.Dal.Date;
                dtaAl.Value = mOspite.Al.Date;
                txtDescrizione.Text = mOspite.Descrizione;
            } 
        }

        public FormOspite()
        {
            InitializeComponent();
        }

        private void Ospite_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ospite.Dal = dtaDal.Value.Date;
            ospite.Al = dtaAl.Value.Date;
            ospite.Descrizione = txtDescrizione.Text;
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(ospite);
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Delete(ospite);
            Close();
        }
    }
}
