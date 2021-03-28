using Crud;
using GemBox.Document;
using GemBox.Spreadsheet;
using GemBox.Spreadsheet.WinFormsUtilities;
using Repository.Anagrafiche;
using Repository.Mappa;
using Repository.Occupazione;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cassa.Ods
{
    public partial class ListaPrenotazioni : Form
    {

        public string TipoStampa { get; set; }
        public bool InCaricamento { get; set; }

        public ListaPrenotazioni()
        {
            InitializeComponent();
        }

        private void NascondiColonne()
        {
            DataGridViewCellStyle styleImporti = new DataGridViewCellStyle()
            {
                Format = "n2",
                Alignment = DataGridViewContentAlignment.MiddleRight
            };
            DataGridViewCellStyle styleData = new DataGridViewCellStyle()
            {
                Format = "dd/MM/yy",
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };


            //dgOds.Columns["Settore"].Visible = false;
            //dgOds.Columns["Operatore"].Visible = false;
            //dgOds.Columns["Posizione"].Visible = false;

            //dgOds.Columns["Id"].Visible = false;
            //dgOds.Columns["IDVendita"].Visible = false;
            //dgOds.Columns["IDPacchetto"].Visible = false;
            dgOds.Columns["IDSettore"].Visible = false;
            //dgOds.Columns["IDPosizione"].Visible = false;

            //dgOds.Columns["Posto"].Visible = false;

            dgOds.Columns["dal"].DefaultCellStyle = styleData;
            dgOds.Columns["al"].DefaultCellStyle = styleData;
            dgOds.Columns["DataScadenzaCopertura"].DefaultCellStyle = styleData;
            dgOds.Columns["DataScadenzaPreventivo"].DefaultCellStyle = styleData;

            dgOds.Columns["Lordo"].DefaultCellStyle = styleImporti;
            dgOds.Columns["Sconto"].DefaultCellStyle = styleImporti;
            dgOds.Columns["Netto"].DefaultCellStyle = styleImporti;
            dgOds.Columns["Incassato"].DefaultCellStyle = styleImporti;
            dgOds.Columns["Saldo"].DefaultCellStyle = styleImporti;
            dgOds.Columns["Prodotti"].DefaultCellStyle = styleImporti;
            dgOds.Columns["Accessori"].DefaultCellStyle = styleImporti;
            dgOds.Columns["Extra"].DefaultCellStyle = styleImporti;


            //dgOds.Columns["PercSconto"].Visible = false;
            //dgOds.Columns["ImportoSconto"].Visible = false;
            //dgOds.Columns["IDPadre"].Visible = false;
            //dgOds.Columns["IDOperatore"].Visible = false;

            dgOds.Columns["Marker"].Visible = false;
        }

        private void Elabora()
        {
            if (InCaricamento)
            { return; }

            List<VenditaControlloContabile> ods;
            ods = Program.ClassePerOccupazione.GetVenditePerControlloContabile(dtaDal.Value.Date, dtaAl.Value.Date, (cboSettori.SelectedItem as Settore).ID);

            switch (TipoStampa)
            {
                case "preventivi":
                    ods = ods.Where(x => x.Incassato == 0).ToList();
                    break;
                case "saldate":
                    ods = ods.Where(x => x.Saldo == 0).ToList();
                    break;
                case "preventiviinscadenza":
                    ods = ods.Where(x => x.Incassato == 0 && x.DataScadenzaPreventivo.HasValue?x.DataScadenzaPreventivo.Value.Date <= DateTime.Today.Date:true).ToList();
                    break;
                case "caparreinscadenza":
                    ods = ods.Where(x => x.DataScadenzaCopertura.Value.Date <= DateTime.Today.Date).ToList();
                    break;
                default:
                    break;
            }
            ods = ods.Where(x => x.IDSettore == (cboSettori.SelectedItem as Settore).ID).ToList();

            if (cboConvenzioni.Text != "*")
                ods = ods.Where(x => x.Convenzione == cboConvenzioni.Text).ToList();

            ods.ForEach(x =>
            {
                if (x.DataScadenzaCopertura.HasValue)
                { if (x.DataScadenzaCopertura.Value.Date < new DateTime(1970, 1, 1)) x.DataScadenzaCopertura = null; }

                if (x.DataScadenzaPreventivo.HasValue)
                    if (x.DataScadenzaPreventivo.Value.Date < new DateTime(1970, 1, 1)) x.DataScadenzaPreventivo = null;
            });

            //ods = ods.Where(x => x.Bagnino == cboBagnini.Text).ToList();
            //ods = ods.OrderBy(x => x.Colonna).OrderBy(x => x.Riga).OrderBy(x => x.Pacchetto).ToList();

            //if (cboConvenzioni.SelectedIndex != 0)
            //{
            //    ods = ods.Where(x => x.Convenzione == cboConvenzioni.Text).ToList();
            //}


            dgOds.DataSource = ods;
            NascondiColonne();

        }




        private void ListaPrenotazioni_Load(object sender, EventArgs e)
        {
            cboZone.DataSource = Program.ProxyProgramma.Zone;
            List<Convenzione> convenzioni = Program.ProxyProgramma.Convenzioni;
            convenzioni.Insert(0, new Convenzione() { ID = 0, RagSoc1 = "*", RagSoc2 = "" });
            cboConvenzioni.DataSource = convenzioni;
        }

        private void cboZone_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboSettori.DataSource = Program.ProxyProgramma.Settori.Where(x => x.Zona.ID == (cboZone.SelectedItem as Zona).ID).ToList();
        }

        private void cboSettori_SelectedIndexChanged(object sender, EventArgs e)
        {
            //List<SettoriBagnini> lista = Program.ClassePerOccupazione.GetListaSettoriBagnini();
            //lista = lista.Where(x => x.IDSettore == (cboSettori.SelectedItem as Settore).ID).ToList();
            //lista.Insert(0, new SettoriBagnini() { ID = 0, IDSettore = (cboSettori.SelectedItem as Settore).ID, Nominativo = "" });
            //cboBagnini.DataSource = lista;
        }

        private void dtaDal_ValueChanged(object sender, EventArgs e)
        {
            dtaAl.MinDate = dtaDal.Value;
        }

        private void btnTutto_Click(object sender, EventArgs e)
        {
            TipoStampa = "tutto";
            Elabora();
        }

        private void btnPreventivi_Click(object sender, EventArgs e)
        {
            TipoStampa = "preventivi";
            Elabora();
        }

        private void btnPreventiviInScadenza_Click(object sender, EventArgs e)
        {
            TipoStampa = "preventiviinscadenza";
            Elabora();
        }

        private void btnCaparreInScadenza_Click(object sender, EventArgs e)
        {
            TipoStampa = "caparreinscadenza";
            Elabora();
        }

        private void btnSaldate_Click(object sender, EventArgs e)
        {
            TipoStampa = "saldate";
            Elabora();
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
                var worksheet = workbook.Worksheets.Add(TipoStampa);


                // From DataGridView to ExcelFile.
                DataGridViewConverter.ImportFromDataGridView(worksheet, this.dgOds, new ImportFromDataGridViewOptions() { ColumnHeaders = true });
                worksheet.Columns[dgOds.Columns["Dal"].Index].Cells.Style.NumberFormat = "dd/MM/yyyy";
                worksheet.Columns[dgOds.Columns["Al"].Index].Cells.Style.NumberFormat = "dd/MM/yyyy";
                worksheet.Columns[dgOds.Columns["DataScadenzaPreventivo"].Index].Cells.Style.NumberFormat = "dd/MM/yyyy";
                worksheet.Columns[dgOds.Columns["DataScadenzaCopertura"].Index].Cells.Style.NumberFormat = "dd/MM/yyyy";

                worksheet.Columns[dgOds.Columns["Lordo"].Index].Cells.Style.NumberFormat = "0.00";
                worksheet.Columns[dgOds.Columns["Sconto"].Index].Cells.Style.NumberFormat = "0.00";
                worksheet.Columns[dgOds.Columns["Netto"].Index].Cells.Style.NumberFormat = "0.00";
                worksheet.Columns[dgOds.Columns["Incassato"].Index].Cells.Style.NumberFormat = "0.00";
                worksheet.Columns[dgOds.Columns["Saldo"].Index].Cells.Style.NumberFormat = "0.00";
                worksheet.Columns[dgOds.Columns["Prodotti"].Index].Cells.Style.NumberFormat = "0.00";
                worksheet.Columns[dgOds.Columns["Accessori"].Index].Cells.Style.NumberFormat = "0.00";
                worksheet.Columns[dgOds.Columns["Extra"].Index].Cells.Style.NumberFormat = "0.00";


                workbook.Save(saveFileDialog.FileName);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ComponentInfo.SetLicense("DEFR-0NDE-HT7P-JZE5");

            Program.VerificaEsistenzaTemplate("TemplateListaVendite.docx");

            var document = DocumentModel.Load(Path.Combine(ParametriGlobali.PathTemplates, "TemplateListaVendite.docx"));

            List<VenditaControlloContabile> source = (dgOds.DataSource as List<VenditaControlloContabile>);
            List<VenditaControlloContabile> Lista0;
            Lista0 = source;
            //List<OdsRecord> Lista1 = new List<OdsRecord>();

            //int righe = source.Count;
            //int separatore = righe / 2;
            //for (int i = 0; i < source.Count - 1; i++)
            //{
            //    if (i < separatore)
            //    {
            //        Lista0.Add(source[i]);
            //    }
            //    else
            //    {
            //        Lista1.Add(source[i]);
            //    }
            //}

            DataTable ListaT0 = Lista0.ListToDataTable();
            // DataTable ListaT1 = Lista1.ListToDataTable();

            ListaT0.TableName = "T0";
            // ListaT1.TableName = "T1";
            // Execute mail merge process for "Items" merge range.
            try
            {
                try
                {
                    document.MailMerge.Execute(ListaT0);
                }
                catch (Exception) { }
                //try
                //{
                //    document.MailMerge.Execute(ListaT1);
                //}
                //catch (Exception) { }


                document.MailMerge.Execute(
                    new
                    {
                        Op = Program.OperatoreAttivo.Nominativo,
                        Today = DateTime.Today.Date.ToShortDateString(),
                        DataDal = dtaDal.Value.ToString("dd/MM/yyyy"),
                        DataAl = dtaAl.Value.ToString("dd/MM/yyyy"),
                        ConteggioT0 = Lista0.Count,
                        NomeStampa = $"Lista vendite - {TipoStampa}"
                    });

            }
            catch (Exception)
            {

            }

            Cassa.Stampa.Preview frm = new Stampa.Preview
            {
                Owner = this,
                NomeStampa = $"Lista vendite - {TipoStampa}",
                Documento = document
            };
            frm.Show();

        }
    }
}
