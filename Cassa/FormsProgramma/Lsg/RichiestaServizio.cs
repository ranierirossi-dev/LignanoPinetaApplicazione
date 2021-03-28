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

namespace Cassa.FormsProgramma.Lsg
{
    public partial class RichiestaServizio : Form
    {

        #region eventi personalizzati
        public class DettaglioEventArgs : EventArgs
        {
            public DettaglioVendita Dettaglio { get; set; }
            public DettaglioEventArgs()
            {
                Dettaglio = new DettaglioVendita();
            }
        }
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
            
            chkLight.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower()=="light");
            chkElite.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "elite");
            chkVip.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "vip");
            chkRoyal.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "rb");
            chkCM.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "cm");
            chkCP.Tag = Program.ProxyProgramma.Pacchetti.Find(x => x.Sigla.ToLower() == "cp");
            
            chkLight.CheckedChanged += CambioParametri;
            chkElite.CheckedChanged += CambioParametri;
            chkVip.CheckedChanged += CambioParametri;
            chkRoyal.CheckedChanged += CambioParametri;
            chkCM.CheckedChanged += CambioParametri;
            chkCP.CheckedChanged += CambioParametri;



            cboSettore.DisplayMember = "DescrizioneCompleta";
            cboSettore.DataSource = Program.PuntoVenditaSelezionato.Settori;

            cboSettore.SelectedIndexChanged += CambioParametri;

            if (DateTime.Today <= Program.configFile.InizioStagione)
            {
                MinDate = Program.configFile.InizioStagione;
            }
            else
            {
                MinDate = DateTime.Today;
            }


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

            if ((chkLight.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) chkLight.Checked = true;
            if ((chkElite.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) chkElite.Checked = true;
            if ((chkVip.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) chkVip.Checked = true;
            if ((chkRoyal.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) chkRoyal.Checked = true;
            if ((chkCM.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) chkCM.Checked = true;
            if ((chkCP.Tag as Pacchetto).Equals(DettaglioInAtto.Pacchetto)) chkCP.Checked = true;




            CambioParametri(null, EventArgs.Empty);


            try
            {
                cboImpianto.Text = DettaglioInAtto.InsegnaPosto2;
            }
            catch (Exception)
            {
                    
            }
        }

        void DtaDalValueChanged(object sender, EventArgs e)
        {
            dtaAl.MinDate = dtaDal.Value.Date;
        }

        void CambioParametri(object sender, EventArgs e)
        {
            ImpostaPostiLiberi();
        }

        private void ImpostaPostiLiberi()
        {
            List<Posto> lista = Program.ClassePerOccupazione.GetPostiLiberi(dtaDal.Value.Date, dtaAl.Value.Date, cboSettore.SelectedItem as Settore, VenditaDaIncludere);

            List<Pacchetto> p = lista.Select(x => x.PacchettoPredefinito).Distinct().ToList();

            // decisione della visibilità
            chkLight.Visible = p.Contains(chkLight.Tag);
            chkElite.Visible = p.Contains(chkElite.Tag);
            chkVip.Visible = p.Contains(chkVip.Tag);
            chkRoyal.Visible = p.Contains(chkRoyal.Tag);
            chkCM.Visible = p.Contains(chkCM.Tag);
            chkCP.Visible = p.Contains(chkCP.Tag);

            if (!chkLight.Checked) lista.RemoveAll(x => x.PacchettoPredefinito.Equals(chkLight.Tag as Pacchetto));
            if (!chkElite.Checked) lista.RemoveAll(x => x.PacchettoPredefinito.Equals(chkElite.Tag as Pacchetto));
            if (!chkVip.Checked) lista.RemoveAll(x => x.PacchettoPredefinito.Equals(chkVip.Tag as Pacchetto));
            if (!chkRoyal.Checked) lista.RemoveAll(x => x.PacchettoPredefinito.Equals(chkRoyal.Tag as Pacchetto));
            if (!chkCM.Checked) lista.RemoveAll(x => x.PacchettoPredefinito.Equals(chkCM.Tag as Pacchetto));
            if (!chkCP.Checked) lista.RemoveAll(x => x.PacchettoPredefinito.Equals(chkCP.Tag as Pacchetto));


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
            if (cboImpianto.Items.Count == 0) return;
            if (cboImpianto.SelectedIndex== -1) return;

            Posto p = cboImpianto.SelectedItem as Posto;

            if (DettaglioSelezionato != null)
            {
                if (DettaglioInAtto == null) DettaglioInAtto = new DettaglioVendita();

                DettaglioInAtto.Dal = dtaDal.Value.Date;
                DettaglioInAtto.Al = dtaAl.Value.Date;
                DettaglioInAtto.Settore = cboSettore.SelectedItem as Settore;
                DettaglioInAtto.Pacchetto = p.PacchettoPredefinito;
                DettaglioInAtto.InsegnaPosto = p.Insegna;
                DettaglioInAtto.InsegnaPosto2 = p.Insegna2;
                DettaglioInAtto.Posizione = p.Posizione;
                DettaglioInAtto.Riga = p.Riga;
                DettaglioInAtto.Colonna = p.Colonna;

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

      
    }
}
