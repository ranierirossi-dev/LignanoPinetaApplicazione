using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Repository.Occupazione;
using Cassa.Forms;
using Cassa.Forms.Lsg;
using System.Web.UI.WebControls;

namespace Cassa
{
    public partial class InfoDettaglioOccupazioneMin : UserControl
    {
        public bool GiaSottoscritto = false;

        public enum ListaCampiModificati
        {
            ImportoLordo,
            PercentualeSconto,
            ImportoSconto,
            DataDal,
            DataAl,
            Posto
        }

        public class DettaglioEventArgs : EventArgs
        {
            public DettaglioVendita NuovoDettaglio { get; set; }
            public DettaglioVendita VecchioDettaglio { get; set; }
            public DettaglioEventArgs()
            {
                NuovoDettaglio = new DettaglioVendita();
                VecchioDettaglio = new DettaglioVendita();
            }
        }

        public class CampoModificatoEventArgs : EventArgs
        {
            public DettaglioVendita VecchioDettaglio { get; set; }
            public DettaglioVendita NuovoDettaglio { get; set; }
            public ListaCampiModificati CampoModificato { get; set; }
        }

        public event EventHandler<DettaglioEventArgs> DettaglioModificato;
        public event EventHandler<DettaglioEventArgs> DeleteDettaglio;

        public event EventHandler<DettaglioEventArgs> SplitDettaglio;
        public event EventHandler<DettaglioEventArgs> TracciaDettaglio;

        public event EventHandler<CampoModificatoEventArgs> CampoModificato;


        private DettaglioVendita OriginalDetail;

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

                OriginalDetail = value;

                dettaglioInterno = value;
                lblPacchetto.Text = Dettaglio.Pacchetto.Sigla;
                lblDal.Text = Dettaglio.Dal.ToString("dd/MM");
                lblAl.Text = Dettaglio.Al.ToString("dd/MM");
                lblGG.Text = "gg. " + (Dettaglio.Al.Subtract(Dettaglio.Dal).TotalDays + 1).ToString();
                if (Dettaglio.ImportoLocked)
                    lblImporto.BackColor = Color.Orange;

                lblImporto.Text = Dettaglio.ImportoLordo.ToString("#,0.00");
                lblSconto.Text = Dettaglio.ImportoSconto.ToString("#,0.00");
                lblPercSconto.Text = Dettaglio.PercSconto.ToString("0");

                lblTotale.Text = Dettaglio.ImportoNetto.ToString("#,0.00");

                lblSettore.Text = Dettaglio.Settore.DescrizioneCompleta + string.Format(" ({0},{1}) - {2}", Dettaglio.Riga.ToString(), Dettaglio.Colonna.ToString(), Dettaglio.ID.ToString());
                lblPosto.Text = Dettaglio.InsegnaPosto;
                lblPosto.Text = Dettaglio.InsegnaPosto2;

                // se accessorio, allora metto lo sfondo in arancione
                if (value.IsProdotto) this.BackColor = Color.SkyBlue;
                if (value.IsAccesorio) this.BackColor = Color.Coral;
                if (value.IsExtra) this.BackColor = Color.LightGreen;
            }
        }
        public InfoDettaglioOccupazioneMin()
        {
            InitializeComponent();
        }

        private void LblPacchetto_Click(object sender, EventArgs e)
        {
            if (Dettaglio.IsExtra) return;
            if (Dettaglio.IsAccesorio) LanciaRichiediAccessorio();
            if (Dettaglio.IsProdotto) LanciaRichiediProdotto();
        }

        private void LanciaRichiediProdotto()
        {
            if (ParametriGlobali.FinestraRichiestaServizio.ToLower() == "default")
            {
                Cassa.Forms.Default.RichiestaServizio frm = new Cassa.Forms.Default.RichiestaServizio();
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
                frm.DettaglioSelezionato += Frm_DettaglioSelezionatoDefault;
                frm.ShowDialog();
            }
            if (ParametriGlobali.FinestraRichiestaServizio.ToLower() == "lp")
            {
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
                frm.DettaglioSelezionato += Frm_DettaglioSelezionato;
                frm.ShowDialog();
            }

        }

        private void LanciaRichiediAccessorio()
        {
            DateTime mDal;
            DateTime mAl;

            Program.InputData.MinDate = Program.configFile.InizioStagione;
            Program.InputData.MaxDate = Program.configFile.FineStagione;
            Program.InputData.Title = "Extra - Accessorio";
            Program.InputData.Message = "Inserire la data INIZIALE di fruizione del servizio (" + Dettaglio.Pacchetto.Sigla + ").";
            Program.InputData.DefaultDate = Dettaglio.Dal;
            Program.InputData.ShowDialog();
            if (!Program.InputData.SelectedDate.HasValue) return;
            mDal = Program.InputData.SelectedDate.Value;

            Program.InputData.MinDate = mDal;
            Program.InputData.MaxDate = Program.configFile.FineStagione;
            Program.InputData.Title = "Extra - Accessorio";
            Program.InputData.Message = "Inserire la data FINALE di fruizione del servizio (" + Dettaglio.Pacchetto.Sigla + ").";
            Program.InputData.DefaultDate = Dettaglio.Al;
            Program.InputData.ShowDialog();
            if (!Program.InputData.SelectedDate.HasValue) return;
            mAl = Program.InputData.SelectedDate.Value;

            Dettaglio.Dal = mDal;
            Dettaglio.Al = mAl;

            DettaglioModificato?.Invoke(this, new DettaglioEventArgs() { NuovoDettaglio = Dettaglio, VecchioDettaglio=OriginalDetail });
        }


        void Frm_DettaglioSelezionato(object sender, Cassa.Eventi.DettaglioEventArgs e)
        {
            DettaglioModificato?.Invoke(this, new DettaglioEventArgs() { NuovoDettaglio = e.Dettaglio, VecchioDettaglio=OriginalDetail });
        }
        void Frm_DettaglioSelezionatoDefault(object sender, Cassa.Eventi.DettaglioEventArgs e)
        {
            DettaglioModificato?.Invoke(this, new DettaglioEventArgs() { NuovoDettaglio = e.Dettaglio, VecchioDettaglio = OriginalDetail });
        }

        private void LblImporto_DoubleClick(object sender, EventArgs e)
        {
            decimal importo = Dettaglio.ImportoLordo;
            string strInput = Microsoft.VisualBasic.Interaction.InputBox("Inserire importo forfetario.", "Modifica importo lordo", importo.ToString("0.00"));
            if (strInput == "") return;
            try
            {
                importo = Convert.ToDecimal(strInput);
            }
            catch (Exception)
            {
                importo = Dettaglio.ImportoLordo;
            }
            Dettaglio.ImportoLordo = importo;

            CampoModificato?.Invoke(this, new CampoModificatoEventArgs() { VecchioDettaglio = OriginalDetail, NuovoDettaglio=Dettaglio, CampoModificato= ListaCampiModificati.ImportoLordo });
        }

        private void BtnSconto_Click(object sender, EventArgs e)
        {
            int percsconto = Dettaglio.PercSconto;
            string strInput = Microsoft.VisualBasic.Interaction.InputBox("Inserire percentuale sconto.", "Modifica sconto", percsconto.ToString("0.00"));
            if (strInput == "") return;
            try
            {
                percsconto = Convert.ToInt32(strInput);
            }
            catch (Exception)
            {
                percsconto = Dettaglio.PercSconto;
            }

            if (percsconto < 0) percsconto = 0;
            if (percsconto > 100) percsconto = 100;

            Dettaglio.PercSconto = percsconto;
            lblPercSconto.Text = percsconto.ToString();

            CampoModificato?.Invoke(this, new CampoModificatoEventArgs() { VecchioDettaglio = OriginalDetail, NuovoDettaglio = Dettaglio, CampoModificato = ListaCampiModificati.PercentualeSconto });
        }

        private void LblSconto_DblClick(object sender, EventArgs e)
        {
            decimal importo = Dettaglio.ImportoSconto;
            string strInput = Microsoft.VisualBasic.Interaction.InputBox("Inserire importo forfetario.", "Modifica importo sconto", importo.ToString("0.00"));
            if (strInput == "") return;
            try
            {
                importo = Convert.ToDecimal(strInput);
            }
            catch (Exception)
            {
                importo = Dettaglio.ImportoSconto;
            }
            Dettaglio.ImportoSconto = importo;

            CampoModificato?.Invoke(this, new CampoModificatoEventArgs() { VecchioDettaglio = OriginalDetail, NuovoDettaglio = Dettaglio, CampoModificato = ListaCampiModificati.ImportoSconto });
        }

        private void Label1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Sicuro di cancellare la riga della vendita?", "Dr - Beach", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            { return; }


            DeleteDettaglio?.Invoke(this, new DettaglioEventArgs() { NuovoDettaglio = OriginalDetail });
        }

        private void InfoDettaglioOccupazioneMin_Load(object sender, EventArgs e)
        {
            ToolTip toolTip = new ToolTip()
            {
                IsBalloon = true,
                ToolTipIcon = ToolTipIcon.Info,
                ToolTipTitle = "DR - Beach",
                ShowAlways = false
            };
            toolTip.SetToolTip(btnSconto, "Applica uno sconto percentuale.");
            toolTip.SetToolTip(lblPacchetto, "Cambia posto, tipo e date del servizio.");
            toolTip.SetToolTip(lblSconto, "Applica sconto in valore.");
            toolTip.SetToolTip(lblDelete, "Cancella il servizio dalla vendita.");
            toolTip.SetToolTip(lblSplit, "Split del servizio su altro posto.");
        }

        private void lblPacchetto_Click(object sender, EventArgs e)
        {

        }

        private void lblSplit_Click(object sender, EventArgs e)
        {
            SplitDettaglio?.Invoke(this, new DettaglioEventArgs() { NuovoDettaglio = Dettaglio });
        }

        private void lblTrace_Click(object sender, EventArgs e)
        {
            TracciaDettaglio?.Invoke(this, new DettaglioEventArgs() { NuovoDettaglio = Dettaglio });
        }

        private void lblPosto_Click(object sender, EventArgs e)
        {

        }

        private void lblImporto_Click(object sender, EventArgs e)
        {

        }
    }
}
