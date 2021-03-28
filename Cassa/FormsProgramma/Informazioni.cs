using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Cassa.FormsProgramma.Lsg;
using Repository.Anagrafiche;
using Repository.Occupazione;
using Repository.Incassi;

namespace Cassa.FormsProgramma
{
    public partial class Informazioni : Form
    {

        public bool EventoModificaGiaIstanziato
        {
            get
            {
                return (VenditaModificata != null);
            }
        }

        public bool EventoRefreshGiaIstanziato
        {
            get
            {
                return (RefreshDati != null);
            }
        }


        #region eventi personalizzati
        public class VenditaEventArgs : EventArgs
        {
            public Vendita Vendita { get; set; }
            public VenditaEventArgs()
            {
                Vendita = new Vendita();
            }
        }

        public event EventHandler<VenditaEventArgs> VenditaModificata;
        //public event EventHandler<VenditaEventArgs> OkPressed;
        //public event EventHandler<VenditaEventArgs> CancelPressed;
        public event EventHandler<VenditaEventArgs> RefreshDati;

        #endregion

        //public Operatore OperatoreCassa { get; set; }



        BindingList<DettaglioVendita> ld = new BindingList<DettaglioVendita>();
        BindingList<Incasso> li = new BindingList<Incasso>();


        private Vendita venditaInterna = new Vendita();
        public Vendita Vendita 
        {
            get
            {
                return venditaInterna;
            }
            set
            {
                venditaInterna = value;

                if (Vendita == null) return;


                lblDal.Text = Vendita.Dal.ToShortDateString();
                lblAl.Text = Vendita.Al.ToShortDateString();
                lblGiorni.Text = (Vendita.Al.Subtract(Vendita.Dal).Days + 1).ToString();
                lblDataCreazione.Text = Vendita.DataCreazione.ToString();
                lblCreatore.Text = Vendita.OperatoreCassa.Nominativo;
                txtNote.Text = Vendita.Annotazioni;


                infoNominativo1.NominativoCliente = Vendita.NominativoCliente;
                lblNumero.Text = "Numero vendita: " + Vendita.ID.ToString();

                RefreshDataRepeater();

                decimal totIncassi = Vendita.Incassi.Sum(x => x.Importo);



                if (Vendita.Chiusa)
                {
                    this.BackColor = Color.Orange;
                    btnCambio.Enabled = false;
                    btnIncasso.Enabled = false;
                    btnRiFrazionamento.Enabled = false;
                    btnChiusura.Enabled = false;
                    btnStorno.Enabled = false;
                    btnSupplementi.Enabled = false;

                    lblChiusaIl.Text = Vendita.DataOraOperazioneChiusura.ToShortDateString();
                    lblChiusa.Visible = true;
                    lblChiusaIl.Visible = true;
                }
                else
                {
                    this.BackColor = SystemColors.Window;
                    btnCambio.Enabled = true;
                    btnIncasso.Enabled = true;
                    btnRiFrazionamento.Enabled = true;
                    btnChiusura.Enabled = true;
                    btnStorno.Enabled = true;
                    btnSupplementi.Enabled = true;

                    lblChiusaIl.Text = Vendita.DataOraOperazioneChiusura.ToShortDateString();
                    lblChiusa.Visible = false;
                    lblChiusaIl.Visible = false;
                }


                if (totIncassi > 0 && totIncassi < Vendita.TotaleLordo)
                {
                    btnIncasso.Text = "Saldo";
                }
                else
                {
                    btnIncasso.Text = "Saldo";
                }

                if (totIncassi >= Vendita.TotaleLordo)
                {
                    btnIncasso.Visible = false;
                }
                else
                {
                    btnIncasso.Visible = true;
                }
            }
        }

        void RefreshDataRepeater()
        {
            ld.Clear();
            li.Clear();
            
            Vendita.Dettagli.ForEach(x => ld.Add(x));
            Vendita.Incassi.ForEach(x => li.Add(x));

            dataRepeater2.DataSource = ld;
            dataRepeater1.DataSource = li;
            
            
            infoVendita1.Vendita = Vendita;

        }

        public Informazioni()
        {
            InitializeComponent();
        }

        private void Informazioni_Load(object sender, EventArgs e)
        {
            infoNominativo1.SelectedNominativo += InfoNominativo1SelectedNominativo;
            
        }

        void InfoNominativo1SelectedNominativo(object sender, InfoNominativo.SelectedNominativoEventArgs e)
        {
            Vendita.NominativoCliente = e.Nominativo;
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(Vendita);
            if (VenditaModificata != null)
                VenditaModificata(this, new VenditaEventArgs() { Vendita = Vendita });
        }




        private void DataRepeater1DrawItem(object sender, Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventArgs e)
        {
            (e.DataRepeaterItem.Controls["infoIncasso"] as InfoIncasso).Incasso = Vendita.Incassi[e.DataRepeaterItem.ItemIndex];
            
            if (!(e.DataRepeaterItem.Controls["infoIncasso"] as InfoIncasso).EventoDeleteGiaIstanziato)
                (e.DataRepeaterItem.Controls["infoIncasso"] as InfoIncasso).DeleteRequest += Informazioni_DeleteRequest;


            if (!(e.DataRepeaterItem.Controls["infoIncasso"] as InfoIncasso).EventoEditGiaIstanziato)
                (e.DataRepeaterItem.Controls["infoIncasso"] as InfoIncasso).EditRequest += Informazioni_EditRequest;


            // gestione della possibilità di modificare record incasso 
            (e.DataRepeaterItem.Controls["infoIncasso"] as InfoIncasso).CanEdit = true;


        }

        #region gestione delle modifiche dell'incasso
        void Informazioni_EditRequest(object sender, InfoIncasso.IncassoEventArgs e)
        {
            FormsProgramma.EditIncasso frm = new FormsProgramma.EditIncasso();
            frm.Incasso = e.Incasso;
            frm.Edit += FrmEditRequest;
            frm.Show();
        }

        void FrmEditRequest(object sender, EditIncasso.EditEventArgs e)
        {
            var i = Vendita.Incassi.Find(x => x.Equals(e.Incasso));
            if (i != null)
            {
                i = e.Incasso;
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(i);
                if (VenditaModificata != null)
                    VenditaModificata(this, new VenditaEventArgs() { Vendita = Vendita });

                RefreshDataRepeater();
            }
            
        }

        void Informazioni_DeleteRequest(object sender, InfoIncasso.IncassoEventArgs e)
        {
            if (Vendita.Incassi.Contains(e.Incasso))
            {
                if (MessageBox.Show("Confermi la cancellazione dell'incasso?", "Incasso", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
                    return;
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Delete(e.Incasso);
                Vendita.Incassi.Remove(e.Incasso);
                if (VenditaModificata != null)
                    VenditaModificata(this, new VenditaEventArgs() { Vendita = Vendita });

                RefreshDataRepeater();
            }
        }
        #endregion

        private void DataRepeater2DrawItem(object sender, Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventArgs e)
        {
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazione).Dettaglio = Vendita.Dettagli[e.DataRepeaterItem.ItemIndex];
        }

        private void BtnCancelClick(object sender, EventArgs e)
        {

        }

        private void BtnOkClick(object sender, EventArgs e)
        {

        }

        private void btnIncasso_Click(object sender, EventArgs e)
        {
            IncassoSuVendita frm = new IncassoSuVendita(sender);
            frm.VenditaModificata += FrmVenditaModificata;
            frm.VenditaInAtto = Vendita;
            frm.Show();
        }

        void FrmVenditaModificata(object sender, IncassoSuVendita.VenditaEventArgs e)
        {
            Vendita.Incassi = e.Vendita.Incassi;

            Vendita = Program.ClassePerOccupazione.GetSingolaVendita(Vendita.ID);

            RefreshDataRepeater();
            if (VenditaModificata != null)
                VenditaModificata(this, new VenditaEventArgs() { Vendita = e.Vendita });
        }


        #region cambio posto ombrellone
        private void btnCambio_Click(object sender, EventArgs e)
        {
            CambioPosto frm = new CambioPosto();
            frm.VenditaInAtto = Vendita;
            frm.VenditaEffettuata += frm_VenditaCambioEffettuato;
            frm.Show();
            Close();

        }

        void frm_VenditaCambioEffettuato(object sender, LsgModifiche.VenditaNormale.VenditaEventArgs e)
        {
            Vendita = Program.ClassePerOccupazione.GetSingolaVendita(Vendita.ID);

            RefreshDataRepeater();
            if (VenditaModificata != null)
                VenditaModificata(this, new VenditaEventArgs() { Vendita = e.Vendita });
        }

     
        #endregion

        private void btnRiFrazionamento_Click(object sender, EventArgs e)
        {
            FrmFrazionamento frmVendita = new FrmFrazionamento();
            frmVendita.RiFrazionamento = true;
            frmVendita.VenditaInAtto = Program.ClassePerOccupazione.GetSingolaVendita(Vendita.ID); 
            frmVendita.VenditaEffettuata += FrmVenditaVenditaEffettuata;
            frmVendita.Show();
            Close();

        }

        void FrmVenditaVenditaEffettuata(object sender, LsgModifiche.VenditaNormale.VenditaEventArgs e)
        {
            Vendita = Program.ClassePerOccupazione.GetSingolaVendita(Vendita.ID);

            if (VenditaModificata != null)
                VenditaModificata(this, new VenditaEventArgs() { Vendita = Vendita });
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            DateTime dataChiusura;
            Program.InputData.Title = "Chiusura";
            Program.InputData.Message = "Selezionare la data di chiusura della vendita.";
            Program.InputData.MinDate = Vendita.Dal;
            Program.InputData.MaxDate = Vendita.Al;
            Program.InputData.DefaultDate = DateTime.Today;
            Program.InputData.ShowDialog();

            if (!Program.InputData.SelectedDate.HasValue) return;
            dataChiusura = Program.InputData.SelectedDate.Value;

            Program.ClassePerLeStampe.ScriviRigaChiusura(Vendita, Program.PuntoVenditaSelezionato.Insegna, "chiusura", "chiusura", 0, Program.OperatoreAttivo.Nominativo, Vendita.DettagliIsProdotto.First().Settore.Zona.Descrizione);
            
            // PRIMA CAMBIO I DETTAGLI DELLA VENDITA PER STAMPARE BOLLETTA
            Vendita vtemp = Program.ClassePerOccupazione.GetSingolaVendita(Vendita.ID);

            List<DettaglioVendita> listaPerChiusura = new List<DettaglioVendita>();

            foreach (DettaglioVendita dettaglio in vtemp.DettagliIsProdotto)
            {
                DettaglioVendita dettaglio2;
                if (dettaglio.Al <= dataChiusura)
                {
                    
                }
                if (dettaglio.Dal <= dataChiusura && dettaglio.Al > dataChiusura)
                {
                    dettaglio2 = dettaglio.Clone();
                    dettaglio2.Dal = dataChiusura;
                    listaPerChiusura.Add(dettaglio2);
                }
                if (dettaglio.Dal>= dataChiusura)
                {
                    listaPerChiusura.Add(dettaglio.Clone());
                }
            }

            vtemp.Dettagli = listaPerChiusura;

            Stampa.StampaBolletta.Stampa(vtemp, "chiusura", 0, listaPerChiusura,0,0,0,0);

            Program.ClassePerOccupazione.ChiudiVendita(Vendita, Program.OperatoreAttivo, dataChiusura);

            if (VenditaModificata != null)
                VenditaModificata(this, new VenditaEventArgs() { Vendita = Vendita });

            Close();

        }

        private void ToolStripButton3Click(object sender, EventArgs e)
        {
            ListaStorniPossibili frm = new ListaStorniPossibili();
            frm.VenditaInAtto = Vendita;
            frm.ShowDialog();

            if (VenditaModificata != null)
                VenditaModificata(this, new VenditaEventArgs() { Vendita = Vendita });
            Close();
            return;
            
            //Vendita v = Vendita;
            //if (MessageBox.Show("Confermi lo storno della vendita ?", "Storno", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
            //    return;
            
            //Program.ClassePerOccupazione.StornaVendita(v, Program.OperatoreAttivo);
            //Program.ClassePerLeStampe.ScriviRigaChiusura(Vendita, Program.PuntoVenditaSelezionato.Insegna, "storno", "storno", 0, Program.OperatoreAttivo.Nominativo);
            //Stampa.StampaBolletta.Stampa(Vendita, "storno", 0, Vendita.Dettagli,-Vendita.TariffaRilevata,0,0, -Vendita.TariffaRilevata);
            //if (VenditaModificata != null)
            //    VenditaModificata(this, new VenditaEventArgs() { Vendita = Vendita });
            //Close();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            AggiungiSupplementiAVendita frm = new AggiungiSupplementiAVendita();
            frm.VenditaInAtto = Vendita;
            frm.VenditaEffettuata += FrmVenditaEffettuata;
            frm.Show();
            Close();
        }

        void FrmVenditaEffettuata(object sender, AggiungiSupplementiAVendita.VenditaEventArgs e)
        {
            Vendita = Program.ClassePerOccupazione.GetSingolaVendita(Vendita.ID);
            if (VenditaModificata != null)
                VenditaModificata(this, new VenditaEventArgs() { Vendita = e.Vendita });
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Stampa.StampaBolletta.Stampa(Vendita, "ristampa", 0, Vendita.Dettagli, Vendita.TariffaRilevata, Vendita.TotaleAcconti, Vendita.Sconto, Vendita.TotaleSaldi);
        }

        private void Informazioni_FormClosing(object sender, FormClosingEventArgs e)
        {
            switch (e.CloseReason)
            {
                case CloseReason.ApplicationExitCall:
                    break;
                case CloseReason.FormOwnerClosing:
                    break;
                case CloseReason.MdiFormClosing:
                    break;
                case CloseReason.None:
                    break;
                case CloseReason.TaskManagerClosing:
                    break;
                case CloseReason.UserClosing:
                    e.Cancel = true;


                    if (Vendita != null)
                    {

                        Vendita.Annotazioni = txtNote.Text;
                        if (Vendita.ID < 1000000000)
                            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(Vendita);

                    }
                    Hide();
                    break;
                case CloseReason.WindowsShutDown:
                    break;
                default:
                    break;
            }
        }

        private void btnConvenzione_Click(object sender, EventArgs e)
        {
        }

        void frm_ConvenzioneSelezionata(object sender, SelezionaConvenzione.SelectedEventArgs e)
        {
            Vendita.ConvenzioneOperatoreTuristico = e.Convenzione;
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(Vendita);
            if (VenditaModificata != null)
                VenditaModificata(this, new VenditaEventArgs() { Vendita = Vendita });

        }

        private void convenzioneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SelezionaConvenzione frm = new SelezionaConvenzione();
            frm.ConvenzioneSelezionata += frm_ConvenzioneSelezionata;
            frm.Show();

        }

        private void modificaImportoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string strInput = Microsoft.VisualBasic.Interaction.InputBox("Inserire importo della prenotazione.", "Valore prenotazione", Vendita.TariffaRilevata.ToString("n2"));
            if (strInput == "") return;
            decimal valore = 0;
            if (decimal.TryParse(strInput.Replace(".",","), out valore))
            {
                Vendita.TariffaRilevata = valore;
                Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(Vendita);
                if (RefreshDati != null)
                    RefreshDati(this, new VenditaEventArgs() { Vendita = Vendita });
                Close();
            }

        }

        private void spostaSupplementoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DettaglioVendita d = (dataRepeater2.CurrentItem.Controls["infoDettaglio"] as InfoDettaglioOccupazione).Dettaglio;
            if (d.IsAccesorio)
            {
                int numpre = 0;
                string snumpre = Microsoft.VisualBasic.Interaction.InputBox("Inserire il numero della vendita di destinazione.", "Sposta supplemento","0");
                if (snumpre == "") return;
                decimal valore = 0;
                if (decimal.TryParse(snumpre.Replace(".", ","), out valore))
                {
                    Vendita v = Program.ClassePerOccupazione.GetSingolaVendita(numpre);
                    if (v != null)
                    {
                        d.Vendita = v;
                        Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(d);
                    }
                }
            }
        }

        private void toolStripButton2_Click_1(object sender, EventArgs e)
        {
            Proroga frm = new Proroga();
            frm.Vendita = this.Vendita;
            frm.ShowDialog();
            Close();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            IncassoSuVendita frm = new IncassoSuVendita(sender);
            frm.VenditaModificata += FrmVenditaModificata;
            frm.VenditaInAtto = Vendita;
            frm.Show();
        }
    }
}
