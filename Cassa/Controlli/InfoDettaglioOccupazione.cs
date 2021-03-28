using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Cassa.Forms
using Repository.Listini;
using Repository.Occupazione;
using Cassa.Forms.Lsg;

namespace Cassa
{
    public partial class InfoDettaglioOccupazione : UserControl
    {
        private bool bCanEdit=false;
        public bool CanEdit 
        {
            get
            {
                return bCanEdit;
            }
            set
            {
                bCanEdit = value;
                btnEdit.Visible = CanEdit;
            }
        }

        public class DettaglioEventArgs : EventArgs
        {
            public DettaglioVendita Dettaglio;

            public DettaglioEventArgs()
            {
                Dettaglio = new DettaglioVendita();
            }
        }

        public bool EventoDettaglioModificatoGiaIstanziato
        {
            get
            {
                return (DettaglioModificato != null);
            }
        }
        
        public event EventHandler<DettaglioEventArgs> DettaglioModificato;

        //public event EventHandler<DettaglioEventArgs> DeleteRequest;
        //public event EventHandler<DettaglioEventArgs> EditRequest;

        private DettaglioVendita dettaglioInterno;
        public DettaglioVendita Dettaglio
        {
            get
            {
                return dettaglioInterno;
            }
            set
            {
                if (value == null) return;
                dettaglioInterno = value;
                lblPacchetto.Text = Dettaglio.Pacchetto.Sigla;
                lblDal.Text = Dettaglio.Dal.ToString("dd/MM");
                lblAl.Text = Dettaglio.Al.ToString("dd/MM");
                lblImporto.Text = Dettaglio.ImportoLordo.ToString("0.00");
                lblSettore.Text =  Dettaglio.Settore.DescrizioneCompleta + string.Format(" ({0},{1})", Dettaglio.Riga.ToString(), Dettaglio.Colonna.ToString()); 
                lblPosto.Text = Dettaglio.InsegnaPosto;
                lblPosto.Text = Dettaglio.InsegnaPosto2;
            }
        }
        public InfoDettaglioOccupazione()
        {
            InitializeComponent();
            
        }

        private void InfoDettaglioOccupazione_Load(object sender, EventArgs e)
        {
            btnEdit.Visible = CanEdit;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //if (DeleteRequest != null)
            //{
            //    DeleteRequest(this, new DettaglioEventArgs() { Dettaglio = Dettaglio });
            //}

        }

        private void BtnEditClick(object sender, EventArgs e)
        {
            switch (Dettaglio.Pacchetto.Sigla.ToLower())
            {
                case "l":
                case "s":
                    return;
                default:
                    break;
            }

            RichiestaServizio frm = new RichiestaServizio();
            try
            {
                frm.Al = Dettaglio.Vendita.Al;
                frm.Dal = Dettaglio.Vendita.Dal;
            }
            catch (Exception)
            {
            }
            frm.VenditaDaIncludere = Dettaglio.Vendita;
            frm.DettaglioInAtto = Dettaglio;
            frm.DettaglioSelezionato += frm_DettaglioSelezionato;
            frm.ShowDialog();
        }

        void frm_DettaglioSelezionato(object sender, RichiestaServizio.DettaglioEventArgs e)
        {
            Dettaglio = e.Dettaglio;
            if (DettaglioModificato!=null)
                DettaglioModificato(this, new DettaglioEventArgs(){Dettaglio= Dettaglio});

        }

        private void lblImporto_Click(object sender, EventArgs e)
        {

        }

        private void lblPosto_Click(object sender, EventArgs e)
        {

        }

        private void lblSettore_Click(object sender, EventArgs e)
        {

        }
    }
}
