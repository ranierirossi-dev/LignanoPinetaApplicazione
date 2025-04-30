using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Repository.Listini;
using Repository.Occupazione;
using Repository.Mappa;
using Repository;
using Repository.Pacchetti;
using Cassa.Eventi;

namespace Cassa.Forms.Lsg
{
    public partial class RichiestaServizio : Form
    {

        #region eventi personalizzati
        public event EventHandler<DettaglioEventArgs> DettaglioSelezionato;
        #endregion

        public DateTime MinDate { get; set; }
        public DateTime MaxDate { get; set; }


        // queste date sono l'inizio e fine della vendita globale
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }
        public Vendita VenditaDaIncludere { get; set; }


        public DettaglioVendita DettaglioInAtto { get; set; }
        private IntervalloGiorni Intervallo
        {
            get
            {
                return Program.ProxyProgramma.IntervalloFromDate(Dal.Date, Al.Date, VenditaDaIncludere.Stagionale);
            }
        }

        public RichiestaServizio()
        {
            InitializeComponent();
        }




        private void RichiestaServizio_Load(object sender, EventArgs e)
        {
            // inizializzazione dei tag sui bottoni dei servizi
            
            rLight.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower()=="light");
            rElite.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "elite");
            rVip.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "vip");
            rRoyal.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "rb");
            rCM.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "cm");
            rCP.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "cp");
            rPicchetto.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "pic");

            rResell.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "resell");



            rLight.CheckedChanged += CambioParametri;
            rElite.CheckedChanged += CambioParametri;
            rVip.CheckedChanged += CambioParametri;
            rRoyal.CheckedChanged += CambioParametri;
            rCM.CheckedChanged += CambioParametri;
            rCP.CheckedChanged += CambioParametri;
            rPicchetto.CheckedChanged += CambioParametri;

            rResell.CheckedChanged += CambioParametri; 


            cboSettore.DisplayMember = "DescrizioneCompleta";
            cboSettore.DataSource = Program.PuntoVenditaSelezionato.Settori;

            cboSettore.SelectedIndexChanged += CambioParametri;

            //if (DateTime.Today <= Program.configFile.InizioStagione)
            //{
                MinDate = Program.configFile.InizioStagione;
            //}
            //else
            //{
            //    MinDate = DateTime.Today;
            //}



            MaxDate = new DateTime(Program.configFile.FineStagione.Year + 1, 12, 31);

            dtaDal.ValueChanged += DtaDalValueChanged;
            dtaDal.ValueChanged += CambioParametri;
            dtaAl.ValueChanged += CambioParametri;

            if (DettaglioInAtto == null)
            {
                CambioParametri(null, EventArgs.Empty);
                return; 
            }

            dtaDal.Value = DettaglioInAtto.Dal;
            dtaAl.Value = DettaglioInAtto.Al;
            lblPostoOriginale.Text = DettaglioInAtto.InsegnaPosto2;


            try
            {
                dtaDal.MaxDate = MaxDate;
                dtaAl.MaxDate = MaxDate;
                dtaDal.MinDate = MinDate;
                dtaAl.MinDate = MinDate;
            }
            catch (Exception)
            {

            }


            cboSettore.SelectedItem = DettaglioInAtto.Settore;

            if ((rLight.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) rLight.Checked = true;
            if ((rElite.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) rElite.Checked = true;
            if ((rVip.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) rVip.Checked = true;
            if ((rRoyal.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) rRoyal.Checked = true;
            if ((rCM.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) rCM.Checked = true;
            if ((rCP.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) rCP.Checked = true;
            if ((rPicchetto.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) rPicchetto.Checked = true;

            

            CambioParametri(null, EventArgs.Empty);


        }


        void DtaDalValueChanged(object sender, EventArgs e)
        {
            dtaAl.MinDate = dtaDal.Value.Date;
        }

        void CambioParametri(object sender, EventArgs e)
        {
            
            
            gbPosto.Visible = !rResell.Checked;



            ImpostaPostiLiberi();
            try
            {
                cboImpianto.Text = DettaglioInAtto.InsegnaPosto2;
            }
            catch (Exception)
            {

            }
        }

        private void ImpostaPostiLiberi()
        {
            List<Posto> lista = Program.ClassePerOccupazione.GetPostiLiberi(dtaDal.Value.Date, dtaAl.Value.Date, cboSettore.SelectedItem as Settore, VenditaDaIncludere);

            List<Pacchetto> p = lista.Select(x => x.PacchettoPredefinito).Distinct().ToList();

            // decisione della visibilità
            rLight.Visible = p.Contains(rLight.Tag);
            rElite.Visible = p.Contains(rElite.Tag);
            rVip.Visible = p.Contains(rVip.Tag);
            rRoyal.Visible = p.Contains(rRoyal.Tag);
            rCM.Visible = p.Contains(rCM.Tag);
            rCP.Visible = p.Contains(rCP.Tag);

            if (!rPicchetto.Checked)
            {
                if (!rLight.Checked) lista.RemoveAll(x => x.PacchettoPredefinito.Equals(rLight.Tag as Pacchetto));
                if (!rElite.Checked) lista.RemoveAll(x => x.PacchettoPredefinito.Equals(rElite.Tag as Pacchetto));
                if (!rVip.Checked) lista.RemoveAll(x => x.PacchettoPredefinito.Equals(rVip.Tag as Pacchetto));
                if (!rRoyal.Checked) lista.RemoveAll(x => x.PacchettoPredefinito.Equals(rRoyal.Tag as Pacchetto));
                if (!rCM.Checked) lista.RemoveAll(x => x.PacchettoPredefinito.Equals(rCM.Tag as Pacchetto));
                if (!rCP.Checked) lista.RemoveAll(x => x.PacchettoPredefinito.Equals(rCP.Tag as Pacchetto));
            }


            try
            {
                cboImpianto.DisplayMember = "Insegna2";
                List<Posto> filtrata = lista.Where(x => x.Insegna2.ToLower().Like(txtCerca.Text.ToLower() + '%')).ToList();
                cboImpianto.DataSource = filtrata;
            }
            catch (Exception)
            {
                cboImpianto.DataSource = null;
                throw;
            }
        }

        private void BtnCancelClick(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnConfermaClick(object sender, EventArgs e)
        {
            if (!rResell.Checked)
            {
                if (cboImpianto.Items.Count == 0) return;
                if (cboImpianto.SelectedIndex == -1) return;
            }

            Posto p = cboImpianto.SelectedItem as Posto;

            if (DettaglioSelezionato != null)
            {
                

                if (DettaglioInAtto == null) DettaglioInAtto = new DettaglioVendita();
                

                DettaglioInAtto.Dal = dtaDal.Value.Date;
                DettaglioInAtto.Al = dtaAl.Value.Date;
                DettaglioInAtto.Settore = cboSettore.SelectedItem as Settore;
                if (!rPicchetto.Checked)
                {
                    if (rResell.Checked)
                    { DettaglioInAtto.Pacchetto = rResell.Tag as Pacchetto; }
                    else
                    { DettaglioInAtto.Pacchetto = p.PacchettoPredefinito; }
                }
                else
                { DettaglioInAtto.Pacchetto = rPicchetto.Tag as Pacchetto; }


                if (p != null) // perchè se è un resell allora è nullo
                {
                    DettaglioInAtto.InsegnaPosto = p.Insegna;
                    DettaglioInAtto.InsegnaPosto2 = p.Insegna2;
                    DettaglioInAtto.Posizione = p.Posizione;
                    DettaglioInAtto.Riga = p.Riga;
                    DettaglioInAtto.Colonna = p.Colonna;
                }


                if (rResell.Checked)
                {
                    DettaglioInAtto.Pacchetto = rResell.Tag as Pacchetto;
                    DettaglioInAtto.InsegnaPosto = "";
                    DettaglioInAtto.InsegnaPosto2 = "";
                    DettaglioInAtto.Posizione = Program.ProxyProgramma.Posizioni.Find(x=> x.Sigla.ToLower()=="s");
                    DettaglioInAtto.Riga = 0;
                    DettaglioInAtto.Colonna = 0;
                }


                DettaglioSelezionato(this, new DettaglioEventArgs() { Dettaglio = DettaglioInAtto });
            }
            Close();
        }

        private void cboSettore_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Settore s = cboSettore.SelectedItem as Settore;
                CambioParametri(null, null);
            }
            catch (Exception)
            {
                MessageBox.Show("Eccezione sulla cboSettore_SelectedIndex");
            }
        }

        private void txtCerca_TextChanged(object sender, EventArgs e)
        {
            CambioParametri(null, null);
        }

        private void rLight_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cboImpianto_DrawItem(object sender, DrawItemEventArgs e)
        {
            int index = e.Index >= 0 ? e.Index : 0;
            var brush = Brushes.Black;

            if (cboImpianto.Items.Count != 0)
            {
                if ((cboImpianto.Items[index] as Posto).Insegna2.ToLower().EndsWith("dx"))
                {
                    brush = Brushes.Blue;
                }
                if ((cboImpianto.Items[index] as Posto).Insegna2.ToLower().EndsWith("sx"))
                {
                    brush = Brushes.Red;
                }
                if ((cboImpianto.Items[index] as Posto).Insegna2.ToLower() == lblPostoOriginale.Text.ToLower())
                {
                    brush = Brushes.White;
                }
                e.DrawBackground();
                e.Graphics.DrawString((cboImpianto.Items[index] as Posto).Insegna2, e.Font, brush, e.Bounds, StringFormat.GenericDefault);
                e.DrawFocusRectangle();

            }
        }

        private void rCP_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rPicchetto_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rResell_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cboImpianto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
