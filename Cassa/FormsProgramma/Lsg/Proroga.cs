using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Repository.Incassi;
using Repository.Listini;
using Repository.Mappa;
using Repository.Occupazione;
using Repository.Pacchetti;

namespace Cassa.FormsProgramma.Lsg
{
    public partial class Proroga : Form
    {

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

                lblDal.Text = Vendita.Dal.ToShortDateString();
                lblAl.Text = Vendita.Al.ToShortDateString();
                lblGiorni.Text = (Vendita.Al.Subtract(Vendita.Dal).Days + 1).ToString();
                lblDataCreazione.Text = Vendita.DataCreazione.ToString();
                lblCreatore.Text = Vendita.OperatoreCassa.Nominativo;
                txtNote.Text = Vendita.Annotazioni;


                infoNominativo1.NominativoCliente = Vendita.NominativoCliente;
                lblNumero.Text = "Numero vendita: " + Vendita.ID.ToString();

                infoVendita1.Vendita = Vendita;

                dtaAl1.MinDate = Vendita.Al.AddDays(1);

            }
        }

        private decimal Sconto
        {
            get
            {
                if (cboSconti.SelectedItem == null) return 0;
                return Math.Round(TotaleProroga * ((KeyValuePair<string, decimal>)cboSconti.SelectedItem).Value / 100, 1);
            }
        }

        private decimal TotaleProroga
        {
            get
            {
                decimal totale = 0;
                if (cboSettore1.Visible) totale += lblImporto1.Tag != null ? (decimal)lblImporto1.Tag : 0;
                if (cboSettore2.Visible) totale += lblImporto2.Tag != null ? (decimal)lblImporto2.Tag : 0;
                if (cboSettore3.Visible) totale += lblImporto3.Tag != null ? (decimal)lblImporto3.Tag : 0;
                return totale;
            }
        }
        public Proroga()
        {
            InitializeComponent();
        }

        private void Proroga_Load(object sender, EventArgs e)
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


            cboSettore1.DisplayMember = "DescrizioneCompleta";
            cboSettore1.DataSource = GetIndipendentDataSource();

            cboSettore2.DisplayMember = "DescrizioneCompleta";
            cboSettore2.DataSource = GetIndipendentDataSource();

            cboSettore3.DisplayMember = "DescrizioneCompleta";
            cboSettore3.DataSource = GetIndipendentDataSource();

            VisualizzaRiga(false, 3);
            VisualizzaRiga(false, 2);

            RicalcolaImporto(1);

        }

        private List<Settore> GetIndipendentDataSource()
        {
            List<Settore> l = new List<Settore>();
            foreach (Settore item in Program.PuntoVenditaSelezionato.Settori)
            {
                l.Add(item);
            }
            return l;
        }

        private void VisualizzaRiga(bool rendivisibile, int riga)
        {
            ComboBox cboSettori;
            ComboBox cboFile;
            ComboBox cboImpianti;
            ComboBox cboPacchetti;
            Label lblImporti;
            DateTimePicker dtaAl;
            switch (riga)
            {
                case 1:
                    cboSettori = cboSettore1;
                    cboFile = cboFila1;
                    cboPacchetti = cboPacchetto1;
                    cboImpianti = cboImpianto1;
                    lblImporti = lblImporto1;
                    dtaAl = dtaAl1;
                    break;
                case 2:
                    cboSettori = cboSettore2;
                    cboFile = cboFila2;
                    cboPacchetti = cboPacchetto2;
                    cboImpianti = cboImpianto2;
                    lblImporti = lblImporto2;
                    dtaAl = dtaAl2;
                    break;
                case 3:
                    cboSettori = cboSettore3;
                    cboFile = cboFila3;
                    cboPacchetti = cboPacchetto3;
                    cboImpianti = cboImpianto3;
                    lblImporti = lblImporto3;
                    dtaAl = dtaAl3;
                    break;
                default:
                    cboSettori = cboSettore1;
                    cboFile = cboFila1;
                    cboPacchetti = cboPacchetto1;
                    cboImpianti = cboImpianto1;
                    lblImporti = lblImporto1;
                    dtaAl = dtaAl1;
                    break;
            }
            dtaAl.Visible = cboSettori.Visible = cboFile.Visible = cboImpianti.Visible = cboPacchetti.Visible = lblImporti.Visible = rendivisibile;
        }


        #region clic su settore
        private void SelectedSettore(int riga)
        {
            Settore settore;
            ComboBox cboFile;
            ComboBox cboImpianti;
            ComboBox cboPacchetti;
            try
            {
                switch (riga)
                {
                    case 1:
                        settore=cboSettore1.SelectedItem as Settore;
                        cboFile = cboFila1;
                        cboPacchetti = cboPacchetto1;
                        cboImpianti = cboImpianto1;
                        break;
                    case 2:
                        settore = cboSettore2.SelectedItem as Settore;
                        cboFile = cboFila2;
                        cboPacchetti = cboPacchetto2;
                        cboImpianti = cboImpianto2;
                        break;
                    case 3:
                        settore = cboSettore3.SelectedItem as Settore;
                        cboFile = cboFila3;
                        cboPacchetti = cboPacchetto3;
                        cboImpianti = cboImpianto3;
                        break;
                    default:
                        settore=cboSettore1.SelectedItem as Settore;
                        cboFile = cboFila1;
                        cboPacchetti = cboPacchetto1;
                        cboImpianti = cboImpianto1;
                        break;
                }


                int maxFile = settore.Righe;
                
                cboFile.Items.Clear();
                for (int i = 1; i <= maxFile; i++)
                {
                    cboFile.Items.Add(i.ToString());
                }
                cboFile.SelectedIndex = 0;

                cboPacchetti.DisplayMember = "Sigla";
                List<Pacchetto> listaPacchetti = new List<Pacchetto>();
                switch (settore.Descrizione.ToLower())
                {
                    case "std":
                        listaPacchetti = Program.ProxyProgramma.Pacchetti.Where(x =>
                        {
                            switch (x.Sigla.ToLower())
                            {
                                case "ols":
                                case "oll":
                                case "oss":
                                    return true;
                                default:
                                    return false;
                            }
                        }).ToList();
                        break;
                    case "oza":
                        listaPacchetti = Program.ProxyProgramma.Pacchetti.Where(x =>
                        {
                            switch (x.Sigla.ToLower())
                            {
                                case "oza":
                                    return true;
                                default:
                                    return false;
                            }
                        }).ToList();
                        break;
                    case "gaz":
                        listaPacchetti = Program.ProxyProgramma.Pacchetti.Where(x =>
                        {
                            switch (x.Sigla.ToLower())
                            {
                                case "gaz":
                                    return true;
                                default:
                                    return false;
                            }
                        }).ToList();
                        break;
                    case "cab":
                        listaPacchetti = Program.ProxyProgramma.Pacchetti.Where(x =>
                        {
                            switch (x.Sigla.ToLower())
                            {
                                case "cab":
                                    return true;
                                default:
                                    return false;
                            }
                        }).ToList();
                        break;
                    default:
                        listaPacchetti = Program.ProxyProgramma.Pacchetti.Where(x =>
                        {
                            switch (x.Sigla.ToLower())
                            {
                                case "ols":
                                case "oll":
                                case "gaz":
                                case "oza":
                                case "oss":
                                case "cab":
                                    return true;
                                default:
                                    return false;
                            }
                        }).ToList();
                        break;
                }

                cboPacchetti.DataSource = listaPacchetti;

                switch (riga)
                {
                    case 1:
                        ImpostaPostiLiberi(riga);
                        break;
                    case 2:
                        ImpostaPostiLiberi(riga);
                        break;
                    case 3:
                        break;
                    default:
                        break;
                }

                

            }
            catch (Exception)
            {
                MessageBox.Show("Eccezione sulla cboSettore_SelectedIndex");
            }

        }

        private void ImpostaPostiLiberi(int riga)
        {
            Settore s;
            ComboBox cboFile;
            ComboBox cboImpianti;
            ComboBox cboPacchetti;
            Label lblImporti;

            DateTime dal;
            DateTime al;

            switch (riga)
            {
                case 1:
                    s = cboSettore1.SelectedItem as Settore;
                    cboFile = cboFila1;
                    cboPacchetti = cboPacchetto1;
                    cboImpianti = cboImpianto1;
                    lblImporti = lblImporto1;
                    dal = Vendita.Al.AddDays(1);
                    al = dtaAl1.Value.Date;
                    break;
                case 2:
                    s = cboSettore2.SelectedItem as Settore;
                    cboFile = cboFila2;
                    cboPacchetti = cboPacchetto2;
                    cboImpianti = cboImpianto2;
                    lblImporti = lblImporto2;
                    dal = dtaAl1.Value.Date.AddDays(1);
                    al = dtaAl2.Value.Date;
                    break;
                case 3:
                    s = cboSettore3.SelectedItem as Settore;
                    cboFile = cboFila3;
                    cboPacchetti = cboPacchetto3;
                    cboImpianti = cboImpianto3;
                    lblImporti = lblImporto3;
                    dal = dtaAl2.Value.Date.AddDays(1);
                    al = dtaAl3.Value.Date;
                    break;
                default:
                    s = cboSettore1.SelectedItem as Settore;
                    cboFile = cboFila1;
                    cboPacchetti = cboPacchetto1;
                    cboImpianti = cboImpianto1;
                    lblImporti = lblImporto1;
                    dal = Vendita.Al.AddDays(1);
                    al = dtaAl1.Value.Date;
                    break;
            }

            try
            {

                List<Posto> lista = Program.ClassePerOccupazione.GetPostiLiberi(dal.Date, al.Date, s, Vendita);

                int fila = 0;
                if (int.TryParse(cboFile.Text, out fila))
                {
                    lista = lista.Where(x => x.Riga == fila).ToList();
                    cboImpianti.DisplayMember = "InsegnaConImpianto";
                    cboImpianti.DataSource = lista;
                }
                else
                {
                    cboImpianti.DataSource = null;
                }
            }
            catch (Exception)
            {
                cboImpianti.DataSource = null;
            }
            RicalcolaImporto(riga);

        }

        private void RicalcolaImporto(int riga)
        {
            Settore s;
            ComboBox cboSettori;
            ComboBox cboFile;
            ComboBox cboImpianti;
            ComboBox cboPacchetti;
            Label lblImporti;

            DateTime dal;
            DateTime al;

            switch (riga)
            {
                case 1:
                    cboSettori = cboSettore1;
                    cboFile = cboFila1;
                    cboPacchetti = cboPacchetto1;
                    cboImpianti = cboImpianto1;
                    lblImporti = lblImporto1;
                    dal = Vendita.Al.AddDays(1);
                    al = dtaAl1.Value.Date;
                    break;
                case 2:
                    cboSettori = cboSettore2;
                    cboFile = cboFila2;
                    cboPacchetti = cboPacchetto2;
                    cboImpianti = cboImpianto2;
                    lblImporti = lblImporto2;
                    dal = dtaAl1.Value.Date.AddDays(1);
                    al = dtaAl2.Value.Date;
                    break;
                case 3:
                    cboSettori = cboSettore3;
                    cboFile = cboFila3;
                    cboPacchetti = cboPacchetto3;
                    cboImpianti = cboImpianto3;
                    lblImporti = lblImporto3;
                    dal = dtaAl2.Value.Date.AddDays(1);
                    al = dtaAl3.Value.Date;
                    break;
                default:
                    cboSettori = cboSettore1;
                    cboFile = cboFila1;
                    cboPacchetti = cboPacchetto1;
                    cboImpianti = cboImpianto1;
                    lblImporti = lblImporto1;
                    dal = Vendita.Al.AddDays(1);
                    al = dtaAl1.Value.Date;
                    break;
            }

            s = cboSettori.SelectedItem as Settore;

            lblImporti.Text = "0";


            try
            {
                int fila = 0;
                if (int.TryParse(cboFile.Text, out fila))
                {
                    List<DettaglioVendita> listaFittizia = new List<DettaglioVendita>();
                    if (cboImpianti.Items.Count > 0)
                    {
                        listaFittizia.Add(new DettaglioVendita() { Dal = dal.Date, Al = al.Date, Pacchetto = cboPacchetti.SelectedItem as Pacchetto, Settore = s, Posizione = (cboImpianti.SelectedItem as Posto).Posizione, Riga = fila, ID = 0 });
                        decimal imp = Program.ProxyProgramma.GetTariffa(Program.ListinoInUso, cboPacchetti.SelectedItem as Pacchetto, (cboImpianti.SelectedItem as Posto).Posizione, dal, al, GetIntervallo(al), false);

                        lblImporti.Text = imp.ToString("n2");
                        lblImporti.Tag = imp;

                    }
                }
            }
            catch (Exception)
            {
                lblImporti.Tag = 0;
            }

            numIncasso.Value = TotaleProroga;
        }

        private IntervalloGiorni GetIntervallo(DateTime al)
        {
            return Program.ProxyProgramma.IntervalloFromDate(Vendita.Dal.Date, al.Date, Vendita.Stagionale);
        }

        #endregion




        private void btnDel2_Click(object sender, EventArgs e)
        {
            if (cboSettore2.Visible)
            {
                VisualizzaRiga(false, 3);
                VisualizzaRiga(false, 2);
            }
            else
            {
                VisualizzaRiga(true, 2);
            }
            RicalcolaImporto(2);
        }

        private void btnDel3_Click(object sender, EventArgs e)
        {
            if (cboSettore2.Visible)
            {
                if (cboSettore3.Visible)
                {
                    VisualizzaRiga(false, 3);
                }
                else
                {
                    VisualizzaRiga(true, 3);
                }
            }
            RicalcolaImporto(3);
        }

        private void cboSettore1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedSettore(1);
        }

        private void cboSettore2_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedSettore(2);
        }

        private void cboSettore3_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedSettore(3);
        }

        private void cboFila1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ImpostaPostiLiberi(1);
        }

        private void cboFila2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ImpostaPostiLiberi(2);
        }

        private void cboFila3_SelectedIndexChanged(object sender, EventArgs e)
        {
            ImpostaPostiLiberi(3);
        }

        private void dtaAl1_ValueChanged(object sender, EventArgs e)
        {
            dtaAl2.MinDate = dtaAl1.Value.Date.AddDays(1);
            ImpostaPostiLiberi(1);
        }

        private void dtaAl2_ValueChanged(object sender, EventArgs e)
        {
            dtaAl3.MinDate = dtaAl2.Value.Date.AddDays(1);
            ImpostaPostiLiberi(2);
        }

        private void dtaAl3_ValueChanged(object sender, EventArgs e)
        {
            ImpostaPostiLiberi(3);
        }

        private void cboPacchetto1_SelectedIndexChanged(object sender, EventArgs e)
        {
            RicalcolaImporto(1);
        }

        private void cboPacchetto2_SelectedIndexChanged(object sender, EventArgs e)
        {
            RicalcolaImporto(2);
        }

        private void cboPacchetto3_SelectedIndexChanged(object sender, EventArgs e)
        {
            RicalcolaImporto(3);
        }

        private void cboImpianto1_SelectedIndexChanged(object sender, EventArgs e)
        {
            RicalcolaImporto(1);
        }

        private void cboImpianto2_SelectedIndexChanged(object sender, EventArgs e)
        {
            RicalcolaImporto(2);
        }

        private void cboImpianto3_SelectedIndexChanged(object sender, EventArgs e)
        {
            RicalcolaImporto(3);
        }

        private void btnConferma_Click(object sender, EventArgs e)
        {

        }

        private DettaglioVendita FromRigaToDettaglio(int riga)
        {
            Settore s;
            ComboBox cboSettori;
            ComboBox cboFile;
            ComboBox cboImpianti;
            ComboBox cboPacchetti;
            Label lblImporti;

            DateTime dal;
            DateTime al;

            switch (riga)
            {
                case 1:
                    cboSettori = cboSettore1;
                    cboFile = cboFila1;
                    cboPacchetti = cboPacchetto1;
                    cboImpianti = cboImpianto1;
                    lblImporti = lblImporto1;
                    dal = Vendita.Al.AddDays(1);
                    al = dtaAl1.Value.Date;
                    break;
                case 2:
                    cboSettori = cboSettore2;
                    cboFile = cboFila2;
                    cboPacchetti = cboPacchetto2;
                    cboImpianti = cboImpianto2;
                    lblImporti = lblImporto2;
                    dal = dtaAl1.Value.Date.AddDays(1);
                    al = dtaAl2.Value.Date;
                    break;
                case 3:
                    cboSettori = cboSettore3;
                    cboFile = cboFila3;
                    cboPacchetti = cboPacchetto3;
                    cboImpianti = cboImpianto3;
                    lblImporti = lblImporto3;
                    dal = dtaAl2.Value.Date.AddDays(1);
                    al = dtaAl3.Value.Date;
                    break;
                default:
                    cboSettori = cboSettore1;
                    cboFile = cboFila1;
                    cboPacchetti = cboPacchetto1;
                    cboImpianti = cboImpianto1;
                    lblImporti = lblImporto1;
                    dal = Vendita.Al.AddDays(1);
                    al = dtaAl1.Value.Date;
                    break;
            }

            try
            {
                s = cboSettori.SelectedItem as Settore;

                lblImporti.Text = "0";

                if (cboImpianti.Items.Count == 0) return null;
                if (cboImpianti.SelectedIndex == -1) return null;

                DettaglioVendita dettaglio = new DettaglioVendita();
                dettaglio.Dal = dal.Date;
                dettaglio.Al = al.Date;
                dettaglio.Settore = cboSettori.SelectedItem as Settore;
                dettaglio.Pacchetto = cboPacchetti.SelectedItem as Pacchetto;
                dettaglio.InsegnaPosto = (cboImpianti.SelectedItem as Posto).Insegna;
                dettaglio.Posizione = (cboImpianti.SelectedItem as Posto).Posizione;
                dettaglio.Riga = (cboImpianti.SelectedItem as Posto).Riga;
                dettaglio.Colonna = (cboImpianti.SelectedItem as Posto).Colonna;
                dettaglio.Vendita = Vendita;
                return dettaglio;
            }
            catch (Exception)
            {
                return null;
            }
        }





        private void SalvataggioVenditaConDettagli()
        {
            DateTime lastAl = Vendita.Al;
            if (cboSettore1.Visible) lastAl = dtaAl1.Value.Date;
            if (cboSettore2.Visible) lastAl = dtaAl2.Value.Date;
            if (cboSettore3.Visible) lastAl = dtaAl3.Value.Date;

            decimal importo = Vendita.TariffaRilevata;

            if (cboSettore1.Visible) importo += (Decimal)lblImporto1.Tag;
            if (cboSettore2.Visible) importo += (Decimal)lblImporto2.Tag;
            if (cboSettore3.Visible) importo += (Decimal)lblImporto3.Tag;

            if (cboSettore1.Visible) Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(FromRigaToDettaglio(1));
            if (cboSettore2.Visible) Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(FromRigaToDettaglio(2));
            if (cboSettore3.Visible) Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(FromRigaToDettaglio(3));

            Vendita.Al = lastAl;
            Vendita.TariffaRilevata = importo;
            Program.ProxyProgramma.RepositoryAttivo.RepoOccupazione.Save(Vendita);
        }

        void FrmSelectedIncassi(object sender, ModalitaIncassoDenaro.IncassiSelezionatiEventArgs e)
        {
            SalvataggioVenditaConDettagli();

            List<DettaglioVendita> dettagli = new List<DettaglioVendita>();
            if (cboSettore1.Visible) dettagli.Add(FromRigaToDettaglio(1));
            if (cboSettore2.Visible) dettagli.Add(FromRigaToDettaglio(2));
            if (cboSettore3.Visible) dettagli.Add(FromRigaToDettaglio(3));

            #region registrazione dell'incasso della vendita
            // ORA REGISTRO L'INCASSO DELLA VENDITA
            // REGISTRO UNA VOCE D'INCASSO PER IL BUONO ED UNA PER IL DENARO INCASSATO
            Vendita.Incassi = new List<Incasso>();
            foreach (Incasso incasso in e.ListaIncassi)
            {
                incasso.Vendita = Vendita;
                incasso.Operatore = Program.OperatoreAttivo;
                incasso.TipoIncasso = Program.tiSaldo;
                incasso.TipoOperazione = "proroga";
                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.Save(incasso);
                Vendita.Incassi.Add(incasso);
            }


            Vendita v = Program.ClassePerOccupazione.GetSingolaVendita(Vendita.ID);

            Program.ClassePerLeStampe.ScriviRigaChiusura(Vendita, Program.PuntoVenditaSelezionato.Insegna, "proroga", "proroga", numIncasso.Value, Program.OperatoreAttivo.Nominativo, Vendita.DettagliIsProdotto.First().Settore.Zona.Descrizione);
            Stampa.StampaBolletta.Stampa(v, "proroga", numIncasso.Value, v.Dettagli, numIncasso.Value, 0, 0, numIncasso.Value);

            #endregion

            Close();
        }

        private void btnIncasso_Click(object sender, EventArgs e)
        {
            List<Incasso> lista = new List<Incasso>();
            lista.Add(new Incasso()
            {
                Buono = new Buono(),
                Vendita = new Vendita(),
                Data = DateTime.Today.Date,
                Importo = numIncasso.Value,
                Operatore = new Repository.Anagrafiche.Operatore(),
                ModalitaIncasso = Program.ProxyProgramma.ModalitaIncasso.Single(x => x.ID == 1),
                TipoIncasso = Program.ProxyProgramma.TipoIncasso.Single(x => x.ID == 1)
            });
            FrmSelectedIncassi(null, new ModalitaIncassoDenaro.IncassiSelezionatiEventArgs() { ListaIncassi = lista });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ModalitaIncassoDenaro frm = new ModalitaIncassoDenaro();
            frm.Distinta = new ModalitaIncassoDenaro.DistintaSingoloIncasso() { TotaleDaIncassare = numIncasso.Value };
            frm.SelectedIncassi += FrmSelectedIncassi;
            frm.ShowDialog();
        }

        private void cboSconti_SelectedIndexChanged(object sender, EventArgs e)
        {
            numIncasso.Value = TotaleProroga - Sconto;
        }



    }
}
