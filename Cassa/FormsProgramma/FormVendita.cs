using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Anagrafiche;
using Repository.Listini;
using Repository.Occupazione;
using Repository.Pacchetti;
using Repository.Mappa;

namespace Cassa.FormsProgramma
{
    public partial class FormVendita : Form
    {
        public PuntoVendita PuntoVendita { get; set; }
        public Operatore OperatoreCassa { get; set; }

        public Nominativo NominativoCliente { get; set; }
        public Listino Listino { get; set; }

        private Pacchetto pacchettoInterno;
        public Pacchetto Pacchetto 
        { 
            get
            {
                return pacchettoInterno;
            } 
            set
            {
                pacchettoInterno = value;
                lblOZA.BackColor=Color.White;
                lblGAZ.BackColor=Color.White;
                lblOLL.BackColor=Color.White;
                lblOLS.BackColor=Color.White;
                lblOSS.BackColor=Color.White;
                lblCAB.BackColor = Color.White;
                if (Pacchetto!= null)
                {
                    switch (Pacchetto.Sigla)
	                {
		                case "OZA":
                            lblOZA.BackColor=Color.Green;
                            break;
		                case "GAZ":
                            lblGAZ.BackColor=Color.Green;
                            break;
		                case "OLL":
                            lblOLL.BackColor=Color.Green;
                            break;
		                case "OLS":
                            lblOLS.BackColor=Color.Green;
                            break;
		                case "OSS":
                            lblOSS.BackColor=Color.Green;
                            break;
                        case "CAB":
                            lblCAB.BackColor = Color.Green;
                            break;
                        default:
                         break;
	                }
                }
                
                ElaboraTariffa(null, null);

            }
        }

        private Posto postoInterno;
        public Posto Posto
        {
            get
            {
                return postoInterno;
            }
            set
            {
                postoInterno = value;
                lblPosto.Text = string.Format("{0}\n({1},{2})", Posto.Insegna, Posto.Riga.ToString(), Posto.Colonna.ToString());

                ElaboraTariffa(null, null);

            }
        }
        //public Posizione Posizione { get; set; }
        private IntervalloGiorni Intervallo 
        {
            get
            {
                return Proxy.ProxyArchivi.IntervalloFromDate(dtaDal.Value.Date, dtaAl.Value.Date);
            }
        }
        
        public DateTime Dal
        {
            get
            {
                return dtaDal.Value.Date;
            }
            set
            {
                dtaDal.Value = value;
                ElaboraTariffa(null, null);

            }
        }
        public DateTime Al 
        {
            get
            {
                return dtaAl.Value.Date;
            }
            set
            {
                dtaAl.Value = value;
                ElaboraTariffa(null, null);

            }
        }

        private decimal TariffaBase {get;set;}

        private decimal tariffacalcolatainterno = 0;
        private decimal TariffaCalcolata 
        {
            get
            {
                return tariffacalcolatainterno;
            }
            set
            {
                tariffacalcolatainterno = value;
                lblRimane.Text = TariffaCalcolata.ToString("n2");
            }
        }

        private decimal Sconto1{
            get 
            { 
                if (cboSconti.SelectedItem==null) return 0;
                return ((KeyValuePair<string, decimal>)cboSconti.SelectedItem).Value;
            }
        }

        public FormVendita()
        {
            InitializeComponent();

            InizializzaFinestra();

            //assegnazione dei pacchetti alle label
        
        }

        private void InizializzaFinestra()
        {
            var pacchi = Proxy.ProxyArchivi.Pacchetti;
            
            lblGAZ.Tag = pacchi.Single(x => x.Sigla == "GAZ");
            lblOZA.Tag = pacchi.Single(x => x.Sigla == "OZA");
            lblOLL.Tag = pacchi.Single(x => x.Sigla == "OLL");
            lblOLS.Tag = pacchi.Single(x => x.Sigla == "OLS");
            lblOSS.Tag = pacchi.Single(x => x.Sigla == "OSS");
            lblCAB.Tag = pacchi.Single(x => x.Sigla == "CAB");
            lblGAZ.Click += SelezionaPacchettoClick;
            lblOZA.Click += SelezionaPacchettoClick;
            lblOLL.Click += SelezionaPacchettoClick;
            lblOSS.Click += SelezionaPacchettoClick;
            lblOLS.Click += SelezionaPacchettoClick;
            lblCAB.Click += SelezionaPacchettoClick;

            var sconti = new List<KeyValuePair<string,decimal>>();
            sconti.Add(new KeyValuePair<string,decimal>("0",0));
            sconti.Add(new KeyValuePair<string,decimal>("5",5));
            sconti.Add(new KeyValuePair<string,decimal>("10",10));
            sconti.Add(new KeyValuePair<string,decimal>("20",20));
            sconti.Add(new KeyValuePair<string,decimal>("30",30));
            cboSconti.DisplayMember="Key";
            cboSconti.ValueMember="Value";
            cboSconti.DataSource = sconti;
        }


        private void SelezionaPacchettoClick(object sender, EventArgs e)
        {
            Label label = sender as Label;
            Pacchetto = label.Tag as Pacchetto;
        }

        private void Vendita_Load(object sender, EventArgs e)
        {
          
        }

        private void ElaboraTariffa(object sender, EventArgs events)
        {

            if (Posto == null) return;

            TariffaBase=Proxy.ProxyArchivi.GetTariffa(Listino, Pacchetto, Posto.Posizione, Dal, Al, Intervallo);
            lblTariffa.Text = TariffaBase.ToString("n2");
            // calcolo degli eventuali sconti
            decimal importoDopoSconto1=0;
            importoDopoSconto1 = TariffaBase - (Sconto1 * TariffaBase / 100);
            TariffaCalcolata = importoDopoSconto1;

        }

        private void NewNominativo()
        {
            SchedaNominativo frm = new SchedaNominativo();
            frm.MdiParent = this.MdiParent;
            frm.Nominativo = new Nominativo();
            frm.NewNominativo += FrmNewNominativo;
            frm.Show();
        }
        void FrmNewNominativo(object sender, SchedaNominativo.ModifiedEventArgs e)
        {
            RepositoryCreator.repoAna.Save(e.Nominativo);
            txtNominativo.Text = e.Nominativo.ToString();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            NewNominativo();
        }

        private void CboScontiSelectedIndexChanged(object sender, EventArgs e)
        {
            ElaboraTariffa(null, null);
        }

        private void DtaDalValueChanged(object sender, EventArgs e)
        {
            dtaAl.MinDate = dtaDal.Value.Date;
            ElaboraTariffa(null, null);
        }

        private void DtaAlValueChanged(object sender, EventArgs e)
        {
            ElaboraTariffa(null, null);
        }

        private void BtnAnticipoClick(object sender, EventArgs e)
        {
            numIncasso.Value = TariffaCalcolata * 20 / 100;
        }

        private void btnSaldo_Click(object sender, EventArgs e)
        {
            numIncasso.Value = TariffaCalcolata;
        }

        private void btnConferma_Click(object sender, EventArgs e)
        {

            NominativoCliente = new Nominativo() { ID=1 };

            Vendita d = new Vendita();
            d.Anno = Dal.Year;
            d.ProgressivoAnno = 0;
            d.TipoVoce = new TipoVoceDettaglioContratto() { ID = 1 };// posto ombrellone (o cabina)
            d.Dal = Dal;
            d.Al = Al;
            d.Qta = 1;
            d.PuntoVendita = PuntoVendita;
            d.OperatoreCassa = OperatoreCassa;
            d.NominativoCliente = NominativoCliente;
            d.ConvenzioneOperatoreTuristico = new Convenzione() { ID = 1 };// CLIENTE PRIVATO
            d.CanalediVendita = new CanaleDiVendita() { ID=1 };// VENDITA ALLA CASSA
            d.Settore = Posto.Settore;
            d.InsegnaPosto = Posto.Insegna;
            d.Riga = Posto.Riga;
            d.Colonna = Posto.Colonna;
            d.Posizione = Posto.Posizione;
            d.Pacchetto = Pacchetto;
            d.Intervallo = Proxy.ProxyArchivi.IntervalloFromDate(Dal, Al);
            d.MezzaGiornata = false;
            d.TariffaRilevata = TariffaBase;
            d.TariffaManuale = TariffaBase;
            d.Sconto1 = Sconto1;
            d.Sconto2 = 0;
            d.TariffaEffettiva = TariffaCalcolata;
            d.AliquotaIva = Pacchetto.Iva;
            d.Annotazioni = "";
            d.Dettagli = new List<DettaglioVendita>() { new DettaglioVendita() { Vendita = d, Dal = Dal, Al = Al, Settore = Posto.Settore, InsegnaPosto = Posto.Insegna, Riga = Posto.Riga, Colonna = Posto.Colonna } };
            RepositoryCreator.repoOccupazione.Save(d);

            // ORA REGISTRO L'INCASSO DELLA VENDITA



            Close();
        }

    }
}
