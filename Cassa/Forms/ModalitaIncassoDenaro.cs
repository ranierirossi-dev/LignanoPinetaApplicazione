using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Repository.Occupazione;
using Repository.Incassi;

namespace Cassa.Forms
{
    public partial class ModalitaIncassoDenaro : Form
    {
        public Vendita VenditaInAtto { get; set; }
        public string TipoOperazione { get; set; }
        public string TipoIncasso { get; set; }
        public string ModalitaPagamento { get; set; }




        public class IncassiSelezionatiEventArgs : EventArgs
        {
            public List<Incasso> ListaIncassi;
        }

        public event EventHandler<IncassiSelezionatiEventArgs> SelectedIncassi;

        public class DistintaSingoloIncasso
        {
            public decimal TotaleDaIncassare { get; set; }
            public decimal Contanti { get; set; }
            public decimal Assegni { get; set; }
            public decimal Pos { get; set; }
            public decimal Bonifico { get; set; }
            public decimal Voucher { get; set; }
            public decimal Pack { get; set; }

            public decimal Quadratura 
            {
                get
                {
                    return TotaleDaIncassare - Contanti - Assegni - Pos - Bonifico - Voucher - Pack;
                }
            }
        }

        public DistintaSingoloIncasso Distinta;

        void CalcoloQuadratura(object sender, EventArgs e)
        {
            Distinta.Contanti = numContanti.Value;
            Distinta.Assegni = numAssegni.Value;
            Distinta.Pos = numPos.Value;
            Distinta.Bonifico = numBonifico.Value;
            Distinta.Voucher = numVoucher.Value;
            Distinta.Pack = numPack.Value;

            numIncasso.Value = Distinta.Quadratura;
        }

        public ModalitaIncassoDenaro()
        {
            InitializeComponent();
        }

        private void ModalitaIncassoDenaro_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;
            
            numTotale.Value = Distinta.TotaleDaIncassare;
            numIncasso.Value = Distinta.TotaleDaIncassare;
        }

        private void BtnConfermaClick(object sender, EventArgs e)
        {
            if (Distinta.Quadratura != 0)
            {
                MessageBox.Show("Quadratura non rispettata!", "Incasso", MessageBoxButtons.OK , MessageBoxIcon.Warning);
                return;
            }

            if (numContanti.Value > 2999)
            {
                MessageBox.Show("Attenzione, impossibile incassare per contanti più di 2.999 euro", "incasso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<Incasso> lista = new List<Incasso>();

            if (Distinta.Contanti != 0)
            {
                lista.Add(new Incasso() {
                    Buono=new Buono(),
                    Vendita= VenditaInAtto,
                    Data= DateTime.Today.Date,
                    Importo= Distinta.Contanti,
                    Operatore= Program.OperatoreAttivo,
                    ModalitaIncasso= Program.ProxyProgramma.ModalitaIncasso.Find(x=> x.Descrizione.ToLower()=="contanti"),
                    TipoIncasso = Program.ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower()== TipoIncasso.ToLower()),
                    TipoOperazione = TipoOperazione,
                    PuntoVendita = Program.PuntoVenditaSelezionato,
                    Settore=Program.SettoreAttivo,
                    CodiceLotteria = ""
                });
            }
            if (Distinta.Pos != 0)
            {
                lista.Add(new Incasso()
                {
                    Vendita = VenditaInAtto,
                    Data = DateTime.Today.Date,
                    Importo = Distinta.Pos,
                    Operatore = Program.OperatoreAttivo,
                    ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Find(x => x.Descrizione.ToLower() == "pos"),
                    TipoIncasso = Program.ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower() == TipoIncasso.ToLower()),
                    TipoOperazione = TipoOperazione,
                    PuntoVendita = Program.PuntoVenditaSelezionato,
                    Settore = Program.SettoreAttivo,
                    CodiceLotteria = txtCodiceLotteria.Text
                });
            }
            if (Distinta.Assegni != 0)
            {
                lista.Add(new Incasso()
                {
                    Vendita = VenditaInAtto,
                    Data = DateTime.Today.Date,
                    Importo = Distinta.Assegni,
                    Operatore = Program.OperatoreAttivo,
                    ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Find(x => x.Descrizione.ToLower() == "assegno"),
                    TipoIncasso = Program.ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower() == TipoIncasso.ToLower()),
                    TipoOperazione = TipoOperazione,
                    PuntoVendita = Program.PuntoVenditaSelezionato,
                    Settore = Program.SettoreAttivo,
                    CodiceLotteria = ""
                });
            }
            if (Distinta.Bonifico != 0)
            {
                lista.Add(new Incasso()
                {
                    Vendita = VenditaInAtto,
                    Data = DateTime.Today.Date,
                    Importo = Distinta.Bonifico,
                    Operatore = Program.OperatoreAttivo,
                    ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Find(x => x.Descrizione.ToLower() == "bonifico"),
                    TipoIncasso = Program.ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower() == TipoIncasso.ToLower()),
                    TipoOperazione = TipoOperazione,
                    PuntoVendita = Program.PuntoVenditaSelezionato,
                    Settore = Program.SettoreAttivo,
                    CodiceLotteria = ""
                });
            }

            if (txtVoucher.Text != "" || Distinta.Voucher != 0)
            {
                lista.Add(new Incasso()
                {
                    Vendita = VenditaInAtto,
                    Data = DateTime.Today.Date,
                    Importo = Distinta.Voucher,
                    Operatore = Program.OperatoreAttivo,
                    ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Find(x => x.Descrizione.ToLower() == "voucher"),
                    Voucher = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetInfoVoucher(txtVoucher.Text),
                    TipoIncasso = Program.ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower() == TipoIncasso.ToLower()),
                    TipoOperazione = TipoOperazione,
                    PuntoVendita = Program.PuntoVenditaSelezionato,
                    Settore = Program.SettoreAttivo,
                    CodiceLotteria = ""
                });
            }

            if (txtPack.Text != "" || Distinta.Pack != 0)
            {
                /// verifica del numero ingressi
                /// 
                Pack p = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetInfoPack(txtPack.Text);
                if (p.Usati >= p.Ingressi)
                {
                    MessageBox.Show("Pack esaurito, operazione impossibile", "incasso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                lista.Add(new Incasso()
                {
                    Vendita = VenditaInAtto,
                    Data = DateTime.Today.Date,
                    Importo = Distinta.Pack,
                    Operatore = Program.OperatoreAttivo,
                    ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Find(x => x.Descrizione.ToLower() == "pack"),
                    Pack = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetInfoPack(txtPack.Text),
                    TipoIncasso = Program.ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower() == TipoIncasso.ToLower()),
                    TipoOperazione = TipoOperazione,
                    PuntoVendita = Program.PuntoVenditaSelezionato,
                    Settore = Program.SettoreAttivo,
                    CodiceLotteria = ""
                });
            }

            SelectedIncassi?.Invoke(this, new IncassiSelezionatiEventArgs() { ListaIncassi = lista });

            Close();
        }

        private void BtnContantiClick(object sender, EventArgs e)
        {
            numContanti.Value = numIncasso.Value;
            numIncasso.Value = Distinta.Quadratura;
        }

        private void BtnAssegniClick(object sender, EventArgs e)
        {
            numAssegni.Value = numIncasso.Value;
            numIncasso.Value = Distinta.Quadratura;
        }

        private void BtnPosClick(object sender, EventArgs e)
        {
            numPos.Value = numIncasso.Value;
            numIncasso.Value = Distinta.Quadratura;

        }

        private void btnBonifico_Click(object sender, EventArgs e)
        {
            numBonifico.Value = numIncasso.Value;
            numIncasso.Value = Distinta.Quadratura;
        }

        private void btnVoucher_Click(object sender, EventArgs e)
        {
            // verifica della validità del voucher
            numVoucher.Value = numIncasso.Value;
            numIncasso.Value = Distinta.Quadratura;

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (txtPack.Text == "")
            {
                if (numPack.Value!=0)
                    btnPack_Click(null, null);
            }
            else
            {
                if (numPack.Value==0)
                    btnPack_Click(null, null);
            }
        }

        private void btnPack_Click(object sender, EventArgs e)
        {
            numPack.Value = numIncasso.Value;
            numIncasso.Value = Distinta.Quadratura;
        }
    }
}
