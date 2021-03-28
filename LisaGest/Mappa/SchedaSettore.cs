using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Mappa;
using Repository.Proxy;

namespace DrBeachAdmin.Mappa
{
    public partial class SchedaSettore : Form
    {
        public Settore Settore { get; set; }

        public event EventHandler<ModifiedEventArgs> UpdSettore;
        public event EventHandler<ModifiedEventArgs> NewSettore;
        public class ModifiedEventArgs : EventArgs
        {
            public Settore Settore { get; set; }
        }
        
        public SchedaSettore()
        {
            InitializeComponent();
            List<Zona> zone = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetZone();
            cboZona.DisplayMember = "descrizione";
            cboZona.ValueMember = "id";
            cboZona.DataSource = zone;

        }

        private void SchedaSettore_Load(object sender, EventArgs e)
        {
            txtId.DataBindings.Add("text", Settore, "ID");
            txtDescrizione.DataBindings.Add("text", Settore, "descrizione");
            cboZona.DataBindings.Add("selecteditem", Settore, "zona");
            
            numRighe.DataBindings.Add("text", Settore, "righe");
            numColonne.DataBindings.Add("text", Settore, "colonne");
            numMqCalpestabili.DataBindings.Add("text", Settore, "mqcalpestabili");
            numMqPaxCovid.DataBindings.Add("text", Settore, "MqPaxCovid");

            txtP1X.Text = Settore.P1.X.ToString();
            txtP2X.Text = Settore.P2.X.ToString();
            txtP3X.Text = Settore.P3.X.ToString();
            txtP4X.Text = Settore.P4.X.ToString();

            txtP1Y.Text = Settore.P1.Y.ToString();
            txtP2Y.Text = Settore.P2.Y.ToString();
            txtP3Y.Text = Settore.P3.Y.ToString();
            txtP4Y.Text = Settore.P4.Y.ToString();

            numMqCalpestabili.Value = Settore.MqCalpestabili;
            numMqPaxCovid.Value = Settore.MqPaxCovid;
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            Settore.P1 = new PointD(decimal.Parse(txtP1X.Text),decimal.Parse(txtP1Y.Text));
            Settore.P2 = new PointD(decimal.Parse(txtP2X.Text),decimal.Parse(txtP2Y.Text));
            Settore.P3 = new PointD(decimal.Parse(txtP3X.Text),decimal.Parse(txtP3Y.Text));
            Settore.P4 = new PointD(decimal.Parse(txtP4X.Text),decimal.Parse(txtP4Y.Text));

            if (Settore.ID == 0)
            {
                NewSettore?.Invoke(this, new ModifiedEventArgs() { Settore = this.Settore });
            }
            else
            {
                UpdSettore?.Invoke(this, new ModifiedEventArgs() { Settore = this.Settore });
            }
            Close();
        }
    }
}
