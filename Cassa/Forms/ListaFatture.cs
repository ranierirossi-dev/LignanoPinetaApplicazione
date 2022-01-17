using Crud;
using GemBox.Document;
using GemBox.Spreadsheet;
using GemBox.Spreadsheet.WinFormsUtilities;
using Repository.Anagrafiche;
using Repository.Incassi;
using Repository.ManagerArchivi;
using Repository.Occupazione;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Repository.Fatture;

namespace Cassa.Forms.Temp
{
    public partial class ListaFatture : Form
    {
        public int IDPuntoVendita;

        public List<FatturaTesta> ListaInterna { get; set; }

        public ListaFatture()
        {
            InitializeComponent();
        }

        private void ListaIncassi_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;
            txtAnno.Text = DateTime.Today.ToString("yyyy");
            
            EseguiLettura();

            List<Tuple<int, string>> Clienti;

            Clienti = ListaInterna.Where(x=> x.RagioneSociale!=null).Select(x => new Tuple<int,string>(x.IDAnagrafica, x.RagioneSociale)).Distinct().ToList();
            
            cboCliente.DataSource = Clienti;
            cboCliente.ValueMember = "Item1";
            cboCliente.DisplayMember = "Item2";

            cboCliente.SelectedIndexChanged += CboCliente_SelectedIndexChanged;

            if (cboCliente.Items.Count>0)
                cboCliente.SelectedIndex = 0;

            EseguiLettura();
        }

        private void CboCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            EseguiLettura();
        }

        private void EseguiLettura()
        {
            ClasseFatturazione f = new ClasseFatturazione(Program.configFile.ConnectionString);

            ListaInterna = f.ListaFatture(Convert.ToInt32(txtAnno.Text.ToDecimal()));

            dgTesta.DataSource = ListaInterna;
            
            LayoutGrids();

        }

        private void LayoutGrids()
        {
            dgTesta.Columns["id"].Visible = false;
            dgTesta.Columns["IDTipoDocumento"].Visible = false;
            dgTesta.Columns["IDAnagrafica"].Visible = false;
            dgTesta.Columns["Nome"].Visible = false;
            dgTesta.Columns["Cognome"].Visible = false;
            dgTesta.Columns["RagioneSociale"].Visible = false;
        }


        private void button1_Click(object sender, EventArgs e)
        {
         

        }

        private void dgLista_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnFiltro_Click(object sender, EventArgs e)
        {
            EseguiLettura();
        }

        private void dgTesta_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgTesta_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                FatturaTesta row = (dgTesta.SelectedRows[0].DataBoundItem as FatturaTesta);

                dgRiga.DataSource = row.Righe;

            }
            catch (Exception)
            {

            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                foreach (DataGridViewRow rowSel in dgTesta.SelectedRows)
                {
                    FatturaTesta testa = (rowSel.DataBoundItem as FatturaTesta);
                    sb.AppendLine(testa.EsolverTES);
                    foreach (FatturaRiga riga in testa.Righe)
                    {
                        string r40 = riga.EsolverRIG30;
                        r40 = r40.Replace("[NR]", testa.Numero);
                        r40 = r40.Replace("[DR]", testa.Data.ToString("dd/MM/yyyy"));
                        r40 = r40.Replace("[TD]", testa.ESOLVER_TIPODOCUMENTO);
                        r40 = r40.Replace("[TRI]", testa.ESOLVER_TIPOREGISTROIVA);
                        r40 = r40.Replace("[CFE]", "DR" + testa.IDAnagrafica.ToString());
                        r40 = r40.Replace("[CCR]", testa.CCR);
                        r40 = r40.Replace("[CCP]", testa.ESOLVER_CODICECONDIZIONEPAGAMENTO);
                        r40 = r40.Replace("[CCI]", testa.ESOLVER_CODICECENTROIMPUTAZIONE);

                        sb.AppendLine(r40);
                    }
                    // calcolo dell'iva
                    decimal imponibile = testa.Righe.Sum(x => x.Imponibile);

                    string rIva = testa.EsolverIVA;

                    rIva = rIva.Replace("[IMPONI]", imponibile.ToString());
                    rIva = rIva.Replace("[CODIVA]", "22");
                    rIva = rIva.Replace("[IMPIVA]", Math.Round((imponibile * 22 / 100), 2).ToString());
                    sb.AppendLine(rIva);

                }


                string export = sb.ToString();
                export = export.Replace("\r", "");
                Clipboard.SetText(export);
            }
            catch (Exception)
            {

            }

            

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
