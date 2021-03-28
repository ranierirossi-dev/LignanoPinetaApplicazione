using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Anagrafiche;
using Repository.Incassi;
using Repository.Occupazione;

namespace Cassa.FormsProgramma
{
    public partial class IncassoSuVendita : Form
    {

        bool incassoSaldo = true;

        #region eventi personalizzati
        public class VenditaEventArgs : EventArgs
        {
            public Vendita Vendita { get; set; }
            public List<Incasso> UltimiIncassi { get; set; }
            public VenditaEventArgs()
            {
                Vendita = new Vendita();
                UltimiIncassi = new List<Incasso>();
            }
        }
        public event EventHandler<VenditaEventArgs> VenditaModificata;
        #endregion

        //public Operatore OperatoreCassa { get; set; }

        Vendita venditaInterna;
        public Vendita VenditaInAtto 
        {
            get
            {
                return venditaInterna;
            }
            set
            {
                venditaInterna=value;
                infoVendita1.Vendita = VenditaInAtto;


                lblNumero.Text = VenditaInAtto.ID.ToString();
                lblDal.Text = VenditaInAtto.Dal.ToShortDateString();
                lblAl.Text = VenditaInAtto.Al.ToShortDateString();
                lblDataCreazione.Text = VenditaInAtto.DataCreazione.ToShortDateString();
                lblGiorni.Text = (VenditaInAtto.Al.Subtract(VenditaInAtto.Dal).Days + 1).ToString();

                
                infoNominativo1.NominativoCliente = VenditaInAtto.NominativoCliente;
                dataRepeater2.DataSource = VenditaInAtto.Dettagli;
                dataRepeater1.DataSource= VenditaInAtto.Incassi;
            }
        }

        private decimal Sconto
        {
            get
            {
                if (cboSconti.SelectedItem == null) return 0;
                return Math.Round(VenditaInAtto.TariffaRilevata * ((KeyValuePair<string, decimal>)cboSconti.SelectedItem).Value / 100,1);
            }
        }

        private decimal ValoreBuono
        {
            get
            {
                decimal importoBuono;
                if (cboBuoni.SelectedIndex != 0)
                    importoBuono = (cboBuoni.SelectedItem as Buono).Importo;
                else
                    importoBuono = 0;

                return importoBuono;            
            }
        }

        private decimal DaPagareSenzaBuono
        {
            get
            {
                return VenditaInAtto.Saldo - ValoreBuono;
            }
        }

        private decimal DaPagare
        {
            get
            {
                return DaPagareSenzaBuono - Sconto;
            }
        }
        

        void VisualizzaImporti()
        {
            if (VenditaInAtto!=null)
            {
                lblTariffa.Text = VenditaInAtto.Saldo.ToString("n2");
                numIncasso.Value = DaPagare;
                lblSconto.Text = Sconto.ToString("n2");
                incassoSaldo = true;
            }

        }
        public IncassoSuVendita(object sender)
        {
            InitializeComponent();
            InizializzaFinestra();
            tipoIncasso = sender.ToString();
        }
        void InizializzaFinestra()
        {
            var sconti = new List<KeyValuePair<string, decimal>>();
            sconti.Add(new KeyValuePair<string, decimal>("- NO -", 0));

            sconti.Add(new KeyValuePair<string, decimal>("10", 10));
            sconti.Add(new KeyValuePair<string, decimal>("15", 15));
            sconti.Add(new KeyValuePair<string, decimal>("20", 20));
            sconti.Add(new KeyValuePair<string, decimal>("25", 25));
            sconti.Add(new KeyValuePair<string, decimal>("30", 30));
            sconti.Add(new KeyValuePair<string, decimal>("35", 35));
            sconti.Add(new KeyValuePair<string, decimal>("40", 40));
            sconti.Add(new KeyValuePair<string, decimal>("45", 45));
            sconti.Add(new KeyValuePair<string, decimal>("50", 50));
            sconti.Add(new KeyValuePair<string, decimal>("100", 100));
            cboSconti.DisplayMember = "Key";
            cboSconti.ValueMember = "Value";
            cboSconti.DataSource = sconti;



            var buoni = Program.ProxyProgramma.Buoni.Where(x => !x.Utilizzato).OrderBy(x => x.Codice).ToList();
            buoni.Insert(0, new Buono() { ID = 0, Codice = "- NO -" });
            cboBuoni.DataSource = buoni;
        }

        private void IncassoSuVendita_Load(object sender, EventArgs e)
        {
            if (VenditaInAtto == null) return;
            {
                VisualizzaImporti();
                if (tipoIncasso == "Saldo")
                {
                    BtnSaldoClick("Saldo",null);
                }
                else
                { BtnAnticipoClick("caparra", null); }
            }
            
        }

        private string tipoIncasso = "saldo";
        private void LayoutFinestra()
        {
            btnAnticipo.BackColor = btnSaldo.BackColor = SystemColors.Control;

            switch (tipoIncasso.ToLower())
            {
                case "acconto":
                    btnAnticipo.BackColor = Color.LightGreen;
                    break;
                case "saldo":
                    btnSaldo.BackColor = Color.LightGreen;
                    break;
                default:
                    break;
            }

        }



        #region bottoni che comandano l'importo all'incasso
        private void BtnAnticipoClick(object sender, EventArgs e)
        {
            incassoSaldo = false;
            tipoIncasso = "acconto";

            if (DaPagareSenzaBuono >= 0 && DaPagareSenzaBuono <= 50)
            {
                numIncasso.Value = DaPagareSenzaBuono;
                numIncasso.Value = 50;
            }
            if (DaPagareSenzaBuono > 50 && DaPagareSenzaBuono <= 250)
            {
                numIncasso.Value = 50;
            }
            if (DaPagareSenzaBuono > 250)
            {
                numIncasso.Value = Math.Round(DaPagareSenzaBuono * 20 / 100,1);
                numIncasso.Value = 100;
            }

            LayoutFinestra();

        }
        private void BtnSaldoClick(object sender, EventArgs e)
        {
            incassoSaldo = true;
            tipoIncasso = "saldo";
            numIncasso.Value = DaPagareSenzaBuono;

            LayoutFinestra();

        }
        #endregion    

        private void CboBuoniSelectedIndexChanged(object sender, EventArgs e)
        {
            VisualizzaImporti();
        }



        private void BtnConfermaClick(object sender, EventArgs e)
        {
            
            if (numIncasso.Value == 0 && cboBuoni.SelectedIndex == 0) return;


            VenditaInAtto.Sconto = Sconto;
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(VenditaInAtto);

            ModalitaIncassoDenaro frm = new ModalitaIncassoDenaro();
            frm.Distinta = new ModalitaIncassoDenaro.DistintaSingoloIncasso() {  TotaleDaIncassare=numIncasso.Value };
            frm.SelectedIncassi += FrmSelectedIncassi;
            frm.ShowDialog();
        }

        void FrmSelectedIncassi(object sender, ModalitaIncassoDenaro.IncassiSelezionatiEventArgs e)
        {
            #region registrazione dell'incasso della vendita
            // ORA REGISTRO L'INCASSO DELLA VENDITA
            //if (cboBuoni.SelectedIndex != 0)
            //{
            //    Incasso incasso = new Incasso();
            //    Buono b = cboBuoni.SelectedItem as Buono;
            //    b.DataUtilizzo = DateTime.Now;
            //    b.Utilizzato = true;
            //    Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(b);
            //    incasso.Data = DateTime.Today.Date;
            //    incasso.Buono = b;
            //    incasso.DataRegistrazione = DateTime.Now;
            //    incasso.Importo = b.Importo;
            //    incasso.Operatore = Program.OperatoreAttivo;
            //    incasso.TipoOperazione = incassoSaldo ? "saldo" : "acconto";
            //    incasso.TipoIncasso = incassoSaldo ? Program.tiSaldo : Program.tiAcconto;
            //    incasso.ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Single(x => x.ID == 5);
            //    incasso.Vendita = VenditaInAtto;
            //    Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
            //    VenditaInAtto.Incassi.Add(incasso);

            //}
            foreach (Incasso incasso in e.ListaIncassi)
            {
                incasso.TipoIncasso = incassoSaldo ? Program.tiSaldo : Program.tiAcconto;
                incasso.Vendita = VenditaInAtto;
                incasso.Operatore = Program.OperatoreAttivo;
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
                VenditaInAtto.Incassi.Add(incasso);
            }

            if (!incassoSaldo)
            {
                Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "acconto", tipoIncasso, numIncasso.Value, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                Stampa.StampaBolletta.Stampa(VenditaInAtto, "acconto", numIncasso.Value, VenditaInAtto.DettagliIsProdotto, VenditaInAtto.TariffaRilevata,numIncasso.Value,0,0);
            }
            else
            {
                Program.ClassePerLeStampe.ScriviRigaChiusura(VenditaInAtto, Program.PuntoVenditaSelezionato.Insegna, "saldo", tipoIncasso, numIncasso.Value, Program.OperatoreAttivo.Nominativo, VenditaInAtto.DettagliIsProdotto.First().Settore.Zona.Descrizione);
                ///////   controllare !!!!! non esce l'acconto.
                Stampa.StampaBolletta.Stampa(VenditaInAtto, "saldo", numIncasso.Value, VenditaInAtto.DettagliIsProdotto, VenditaInAtto.TariffaRilevata, VenditaInAtto.TotaleAcconti, Sconto, numIncasso.Value); 
                // stampare solo l'ombrellone e non i supplementi

            }


            if (VenditaModificata != null)
                VenditaModificata(this, new VenditaEventArgs() { Vendita = VenditaInAtto, UltimiIncassi=e.ListaIncassi });

            Close();
            #endregion
        }

        private void dataRepeater1_CurrentItemIndexChanged(object sender, EventArgs e)
        {

        }

        private void DataRepeater1DrawItem(object sender, Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventArgs e)
        {
            (e.DataRepeaterItem.Controls["infoIncasso"] as InfoIncasso).Incasso = VenditaInAtto.Incassi[e.DataRepeaterItem.ItemIndex];
        }

        private void DataRepeater2DrawItem(object sender, Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventArgs e)
        {
            (e.DataRepeaterItem.Controls["infoDettaglio"] as InfoDettaglioOccupazione).Dettaglio = VenditaInAtto.DataSourceDettagli[e.DataRepeaterItem.ItemIndex];
        }

        private void cboSconti_SelectedIndexChanged(object sender, EventArgs e)
        {
            VisualizzaImporti();
        }



 
    }
}
