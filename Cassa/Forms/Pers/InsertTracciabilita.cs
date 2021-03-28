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

namespace Cassa.Forms.Pers
{
    public partial class InsertTracciabilita : Form
    {
        public int IDDettaglio { get; set; }
        public string Testo { get; set; }

        public InsertTracciabilita()
        {
            InitializeComponent();
        }

        private void Tracciabilita_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTesto.Text == "") Close();
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save<Tracciabilita>(new Tracciabilita() { IDDettaglio = this.IDDettaglio, Testo = txtTesto.Text });
            Close();
        }
    }
}
