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

namespace Cassa.Forms
{
    public partial class ListaDaFatturare : Form
    {
        public int IDPuntoVendita;

        public List<DaFatturare> ListaInterna { get; set; }

        public ListaDaFatturare()
        {
            InitializeComponent();
        }

        private void ListaIncassi_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;
            ClasseFatturazione f = new ClasseFatturazione(Program.configFile.ConnectionString);

            ListaInterna = f.GetDaFatturare();

            List<Tuple<int, string>> Clienti;

            Clienti = ListaInterna.Where(x=> x.RagioneSociale!=null).Select(x => new Tuple<int,string>(x.IdNominativo, x.RagioneSociale)).Distinct().ToList();

            Clienti.Insert(0, new Tuple<int, string>(0, "*"));

            cboCliente.DataSource = Clienti;
            cboCliente.ValueMember = "Item1";
            cboCliente.DisplayMember = "Item2";

            cboCliente.SelectedIndexChanged += CboCliente_SelectedIndexChanged;
            dtaData.ValueChanged += DtaData_ValueChanged;
            chkFiltraData.CheckedChanged += ChkFiltraData_CheckedChanged;

            dgLista.SelectionChanged += DgLista_SelectionChanged;
            dgLista.CellValueChanged += DgLista_CellValueChanged;


            if (cboCliente.Items.Count>0)
                cboCliente.SelectedIndex = 0;

            EseguiLettura();

        }

        private void DgLista_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            var colonna = dgLista.Columns[e.ColumnIndex].Name;
            switch (dgLista.Columns[e.ColumnIndex].Name.ToLower())
            {
                case "fatturare":
                    // prima di tutto vedo se ho tutti selezionati 
                    if (cboCliente.Text == "*")
                    {
                        int indice = cboCliente.FindStringExact(dgLista.Rows[e.RowIndex].Cells[dgLista.Columns["RAGIONESOCIALE"].Index].Value.ToString());
                        if (indice != -1)
                        {
                            cboCliente.SelectedIndex = indice;
                        }
                        return;
                    }


                    if ((bool)dgLista.Rows[e.RowIndex].Cells[e.ColumnIndex].Value)
                    { 
                        txtNumeroFattura.Text = dgLista.Rows[e.RowIndex].Cells[dgLista.Columns["N_FATTURA"].Index].Value.ToString(); 
                    }
                    else
                    {
                        txtNumeroFattura.Text = "";
                    }

                    break;
                default:
                    break;
            }
            string b = "";
        }

        private void DgLista_SelectionChanged(object sender, EventArgs e)
        {
            string a = "";
        }

        private void ChkFiltraData_CheckedChanged(object sender, EventArgs e)
        {
            EseguiLettura();
        }

        private void DtaData_ValueChanged(object sender, EventArgs e)
        {
            EseguiLettura();
        }

        private void CboCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            EseguiLettura();
        }

        private void EseguiLettura()
        {
            ClasseFatturazione f = new ClasseFatturazione(Program.configFile.ConnectionString);

            ListaInterna = f.GetDaFatturare();


            if (cboCliente.Text == "*")
            {
                if (chkFiltraData.Checked)
                {
                    dgLista.DataSource = ListaInterna.Where(x => x.DataRegistrazione.Date == dtaData.Value.Date).OrderBy(x => x.Convenzione).ToList();
                }
                else
                {
                    dgLista.DataSource = ListaInterna.OrderBy(x => x.Convenzione).ToList();
                }
            }
            else
            {
                if (chkFiltraData.Checked)
                {
                    dgLista.DataSource = ListaInterna.Where(x => x.RagioneSociale == cboCliente.Text && x.DataRegistrazione.Date == dtaData.Value.Date).OrderBy(x => x.Convenzione).ToList();
                }
                else
                {
                    dgLista.DataSource = ListaInterna.Where(x => x.RagioneSociale == cboCliente.Text).OrderBy(x => x.Convenzione).ToList();
                }
            }
            LayoutGrids();
        }

        private void LayoutGrids()
        {
            dgLista.Columns["IDvendita"].Visible = false;
            dgLista.Columns["IDdettaglio"].Visible = false;
            dgLista.Columns["idnominativo"].Visible = false;
            dgLista.Columns["IDConvenzione"].Visible = false;
            //dgLista.Columns["RAGIONESOCIALE"].Visible = false;
            dgLista.Columns["COGNOME"].Visible = false;
            dgLista.Columns["NOME"].Visible = false;

        }


        private void button1_Click(object sender, EventArgs e)
        {
            // CREAZIONE DI UN RECORD DELLA FATTURA NUOVA
            Tuple<int, string> c = cboCliente.SelectedItem as Tuple<int, string>;

            if (c.Item1 == 0)
            {
                MessageBox.Show("Selezionare il cliente, non posso emettere fattura con 'tutti'", "Dr-Beach", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }



            ClasseFatturazione f = new ClasseFatturazione(Program.configFile.ConnectionString);
            
            int idfattura = f.GetIdNuovaFattura(dtaDataFattura.Value.Date, txtNumeroFattura.Text, c.Item1);
            // CICLO SULLE RIGHE E QUINDI INSERIRLE ASSOCIATE ALL ATESTATA APPENA CREATA
            foreach (DaFatturare item in dgLista.DataSource as List<DaFatturare>)
            {
                if (item.Fatturare)
                {
                    int idriga = f.GetIdNuovaRigaFattura(item.IdVendita, idfattura, item.Dal.ToShortDateString() + "->" + item.Al.ToShortDateString() + " " + item.Settore + " " + item.Posto, 1, item.Tariffa, 22);
                }
            }




            return;

            SpreadsheetInfo.SetLicense("EGHB-DSLE-P0K9-AV5L");
            var saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "XLS files (*.xls)|*.xls|XLT files (*.xlt)|*.xlt|XLSX files (*.xlsx)|*.xlsx|XLSM files (*.xlsm)|*.xlsm|XLTX (*.xltx)|*.xltx|XLTM (*.xltm)|*.xltm|ODS (*.ods)|*.ods|OTS (*.ots)|*.ots|CSV (*.csv)|*.csv|TSV (*.tsv)|*.tsv|HTML (*.html)|*.html|MHTML (.mhtml)|*.mhtml|PDF (*.pdf)|*.pdf|XPS (*.xps)|*.xps|BMP (*.bmp)|*.bmp|GIF (*.gif)|*.gif|JPEG (*.jpg)|*.jpg|PNG (*.png)|*.png|TIFF (*.tif)|*.tif|WMP (*.wdp)|*.wdp";
            saveFileDialog.FilterIndex = 3;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                var workbook = new ExcelFile();
                var worksheet = workbook.Worksheets.Add("Lista da fatturare");


                // From DataGridView to ExcelFile.
                DataGridViewConverter.ImportFromDataGridView(worksheet, this.dgLista, new ImportFromDataGridViewOptions() { ColumnHeaders = true });
                
                worksheet.Columns[dgLista.Columns["Tariffa"].Index].Cells.Style.NumberFormat = "0.00";
                workbook.Save(saveFileDialog.FileName);
            }

        }

        private void dtaDal_ValueChanged_1(object sender, EventArgs e)
        {

        }

        private void cboOperatori_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void dgLista_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cboCliente_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
