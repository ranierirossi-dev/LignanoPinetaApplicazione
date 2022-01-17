using Crud;
using GemBox.Document;
using GemBox.Spreadsheet;
using GemBox.Spreadsheet.WinFormsUtilities;
using Repository.Anagrafiche;
using Repository.Incassi;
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

namespace Cassa.Forms
{
    public partial class ListaIncassi : Form
    {
        public int IDPuntoVendita;

        public ListaIncassi()
        {
            InitializeComponent();
        }

        private void ListaIncassi_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.Ombrellone;
            cboPuntovendita.DataSource = Program.ProxyProgramma.PuntiVendita;
            cboPuntovendita.ValueMember = "ID";
            cboPuntovendita.DisplayMember = "Insegna";
            

            cboPuntovendita.SelectedIndexChanged += CboPuntovendita_SelectedIndexChanged;
            cboOperatori.SelectedIndexChanged += CboOperatori_SelectedIndexChanged;

            dtaDal.ValueChanged += DtaDal_ValueChanged;


            if (IDPuntoVendita != 0)
                cboPuntovendita.SelectedValue = IDPuntoVendita;

            dgIncassi.DataBindings.Add(new Binding("Visible", radioElencoCompleto, "Checked"));
            dgModalita.DataBindings.Add(new Binding("Visible", radioCassa, "Checked"));
            dgTipoOperazione.DataBindings.Add(new Binding("Visible", radioTipoOperazione, "Checked"));


            EseguiLettura();
        }

        private void CboOperatori_SelectedIndexChanged(object sender, EventArgs e)
        {
            EseguiLettura();
        }

        private void DtaDal_ValueChanged(object sender, EventArgs e)
        {
            CaricaOperatori();
            EseguiLettura();

        }

        private void CboPuntovendita_SelectedIndexChanged(object sender, EventArgs e)
        {
            CaricaOperatori();
            EseguiLettura();
        }

        private void CaricaOperatori()
        {
            List<ItemChiusura> lista = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetChiusura((cboPuntovendita.SelectedItem as PuntoVendita).ID, dtaDal.Value.Date);
            List<string> operatori = lista.Select(x => x.Operatore).Distinct().ToList();
            operatori.Insert(0, "*");
            cboOperatori.DataSource = operatori;
        }

        private void EseguiLettura()
        {
            List<ItemChiusura> lista = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetChiusura((cboPuntovendita.SelectedItem as PuntoVendita).ID, dtaDal.Value.Date);
            if (cboOperatori.Text != "*")
            {
                lista = lista.Where(x => x.Operatore == cboOperatori.Text).ToList();
            }
            dgIncassi.DataSource = lista;

            List<GroupChiusura> incassi = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetChiusura_ModalitaIncasso((cboPuntovendita.SelectedItem as PuntoVendita).ID, dtaDal.Value.Date);
            if (cboOperatori.Text != "*")
            {
                incassi = incassi.Where(x => x.Operatore == cboOperatori.Text).ToList();
            }
            dgModalita.DataSource = incassi;

            List<GroupChiusura> tipoOp = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetChiusura_TipoOperazione((cboPuntovendita.SelectedItem as PuntoVendita).ID, dtaDal.Value.Date);
            if (cboOperatori.Text != "*")
            {
                tipoOp = tipoOp.Where(x => x.Operatore == cboOperatori.Text).ToList();
            }
            dgTipoOperazione.DataSource = tipoOp;

            LayoutGrids();

        }

        private void LayoutGrids()
        {
            dgIncassi.Columns["PuntoVendita"].Visible = false;
            dgModalita.Columns["PuntoVendita"].Visible = false;
            dgTipoOperazione.Columns["PuntoVendita"].Visible = false;

            if (cboOperatori.Text != "*")
            {
                dgIncassi.Columns["Operatore"].Visible = false;
                dgModalita.Columns["Operatore"].Visible = false;
                dgTipoOperazione.Columns["Operatore"].Visible = false;
            }

        }


        private void button1_Click(object sender, EventArgs e)
        {

            SpreadsheetInfo.SetLicense("EGHB-DSLE-P0K9-AV5L");
            var saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "XLS files (*.xls)|*.xls|XLT files (*.xlt)|*.xlt|XLSX files (*.xlsx)|*.xlsx|XLSM files (*.xlsm)|*.xlsm|XLTX (*.xltx)|*.xltx|XLTM (*.xltm)|*.xltm|ODS (*.ods)|*.ods|OTS (*.ots)|*.ots|CSV (*.csv)|*.csv|TSV (*.tsv)|*.tsv|HTML (*.html)|*.html|MHTML (.mhtml)|*.mhtml|PDF (*.pdf)|*.pdf|XPS (*.xps)|*.xps|BMP (*.bmp)|*.bmp|GIF (*.gif)|*.gif|JPEG (*.jpg)|*.jpg|PNG (*.png)|*.png|TIFF (*.tif)|*.tif|WMP (*.wdp)|*.wdp";
            saveFileDialog.FilterIndex = 3;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                var workbook = new ExcelFile();
                var worksheet = workbook.Worksheets.Add("Lista incassi");


                // From DataGridView to ExcelFile.
                DataGridViewConverter.ImportFromDataGridView(worksheet, this.dgIncassi, new ImportFromDataGridViewOptions() { ColumnHeaders = true });
                
                worksheet.Columns[dgIncassi.Columns["Caparra"].Index].Cells.Style.NumberFormat = "0.00";
                worksheet.Columns[dgIncassi.Columns["Corrispettivo"].Index].Cells.Style.NumberFormat = "0.00";
                worksheet.Columns[dgIncassi.Columns["RimaneDaPagare"].Index].Cells.Style.NumberFormat = "0.00";


                workbook.Save(saveFileDialog.FileName);
            }

        }

        private void dtaDal_ValueChanged_1(object sender, EventArgs e)
        {

        }

        private void cboOperatori_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ComponentInfo.SetLicense("DEFR-0NDE-HT7P-JZE5");

            Program.VerificaEsistenzaTemplate("TemplateListaIncassi.docx");

            var document = DocumentModel.Load(Path.Combine(ParametriGlobali.PathTemplates, "TemplateListaIncassi.docx"));

            DataTable ListaT0 = (dgIncassi.DataSource as List<ItemChiusura>).ListToDataTable();
            DataTable ListaT1 = (dgModalita.DataSource as List<GroupChiusura>).ListToDataTable();
            DataTable ListaT2 = (dgTipoOperazione.DataSource as List<GroupChiusura>).ListToDataTable();

            ListaT0.TableName = "T0";
            ListaT1.TableName = "T1";
            ListaT2.TableName = "T2";


            // Execute mail merge process for "Items" merge range.
            try
            {
                try
                {
                    document.MailMerge.Execute(ListaT0);
                }
                catch (Exception) {}

                try
                {
                    document.MailMerge.Execute(ListaT1);
                }
                catch (Exception) { }
                try
                {
                    document.MailMerge.Execute(ListaT2);
                }
                catch (Exception) { }

                document.MailMerge.Execute(
                    new
                    {
                        Op = Program.OperatoreAttivo.Nominativo,
                        Today = DateTime.Today.Date.ToShortDateString(),
                        DataLista = dtaDal.Value.ToShortDateString(),
                        ConteggioT0 = ListaT0.Rows.Count,
                        ConteggioT1 = ListaT1.Rows.Count,
                        ConteggioT2 = ListaT2.Rows.Count,
                        CaparraT0 = (dgIncassi.DataSource as List<ItemChiusura>).Sum(x => x.Caparra),
                        CorrispettivoT0 = (dgIncassi.DataSource as List<ItemChiusura>).Sum(x => x.Corrispettivo),
                        CaparraT1 = (dgModalita.DataSource as List<GroupChiusura>).Sum(x => x.Caparra),
                        CorrispettivoT1 = (dgModalita.DataSource as List<GroupChiusura>).Sum(x => x.Corrispettivo),
                        CaparraT2 = (dgTipoOperazione.DataSource as List<GroupChiusura>).Sum(x => x.Caparra),
                        CorrispettivoT2 = (dgTipoOperazione.DataSource as List<GroupChiusura>).Sum(x => x.Corrispettivo),

                    });

            }
            catch (Exception)
            {

            }

            Cassa.Stampa.Preview frm = new Stampa.Preview
            {
                Owner = this,
                NomeStampa = "ListaIncassi",
                Documento = document
            };
            frm.Show();
        }
    }
}
