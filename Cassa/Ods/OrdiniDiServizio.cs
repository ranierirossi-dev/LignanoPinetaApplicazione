using Repository.Mappa;
using Repository.Occupazione;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Crud;
using Repository.Anagrafiche;
using GemBox.Spreadsheet.WinFormsUtilities;
using GemBox.Spreadsheet;
using System.Configuration;
using GemBox.Document;
using System.IO;

namespace Cassa.Ods
{
    public partial class OrdiniDiServizio : Form
    {
        private string tipoStampa = "";
        public string TipoStampa { get { return tipoStampa; } set { tipoStampa = value; lblTipoStampa.Text = value; } }
        public bool InCaricamento { get; set; }
        public OrdiniDiServizio()
        {
            InitializeComponent();
        }

        private void Elabora()
        {
            if (InCaricamento)
            { return; }

            List<OdsRecord> ods;
            List<OdsRecord> odsDay1;

            switch (TipoStampa)
            {
                case "arrivi":
                    ods = Program.ClassePerOccupazione.OdsArrivi(dtaData.Value.Date);
                    CompletaAccessori(ods);

                    break;
                case "presenti":
                    ods = Program.ClassePerOccupazione.OdsPresenti(dtaData.Value.Date);
                    CompletaAccessori(ods);

                    break;
                case "partenze":
                    ods = Program.ClassePerOccupazione.OdsPartiteIeri(dtaData.Value.Date);
                    CompletaAccessori(ods);

                    break;
                case "scadenze":

                    ods = Program.ClassePerOccupazione.OdsPresenti(dtaData.Value.Date);
                    odsDay1 = Program.ClassePerOccupazione.OdsPresenti(dtaData.Value.Date.AddDays(1));
                    CompletaAccessori(ods);
                    CompletaAccessori(odsDay1);
                    foreach (OdsRecord item in ods)
                    {
                        OdsRecord odsrecordDay1 = odsDay1.Where(x => x.Settore == item.Settore && x.Riga == item.Riga && x.Colonna == item.Colonna).FirstOrDefault();
                        if (odsrecordDay1 != null)
                        {
                            if (odsrecordDay1.Accessori == item.Accessori)
                            {
                                item.Marker = true;
                            }
                        }
                        else
                        {
                            if (item.Accessori == null)
                            {
                                item.Marker = true;
                            }
                            if (item.Accessori != null )
                            {
                                if (item.Accessori == "")
                                {
                                    item.Marker = true;
                                }
                            }
                        }
                    }
                    ods.RemoveAll(x => x.Marker);
                    break;
                default:
                    ods = null;TipoStampa="";
                    break;
            }

            if (ods == null)
            {
                dgOds.DataSource = ods;
                return;

            }

            ods = ods.Where(x => x.IDSettore == (cboSettori.SelectedItem as Settore).ID).ToList();
            if (cboBagnini.Text != "")
            { 
                ods = ods.Where(x => x.Bagnino == cboBagnini.Text).ToList(); 
            }
            
            ods = ods.OrderBy(x => x.Colonna).OrderBy(x => x.Riga).OrderBy(x => x.Pacchetto).ToList();

            var valoriValidi = new HashSet<string> { "cliente privato", "internet" };

            // privati ed internet
            if ((tipoStampa != "scadenze") && ((Convenzione)cboConvenzioni.SelectedValue).ID == 0)
            {
                ods = ods.Where(x => valoriValidi.Contains(x.Convenzione.ToLower())).ToList();
            }
            //convenzione specifica
            if (((Convenzione)cboConvenzioni.SelectedValue).ID > 0)
            {
                ods = ods.Where(x => x.Convenzione == cboConvenzioni.Text).ToList();
            }
            // tutti quanti indistintamente
            if (((Convenzione)cboConvenzioni.SelectedValue).ID == -1)
            {
                //ods = ods.Where(x => x.Accessori.ToLower() != "").ToList();
            }
            // solo accessori
            if (((Convenzione)cboConvenzioni.SelectedValue).ID == -2)
            {
                ods = ods.Where(x => x.Accessori != null).ToList();
            }

            dgOds.DataSource = ods;
            NascondiColonne();

        }

        private void NascondiColonne()
        {
            
            dgOds.Columns["Id"].Visible = false;
            dgOds.Columns["IDVendita"].Visible = false;
            dgOds.Columns["IDPacchetto"].Visible = false;
            dgOds.Columns["IDSettore"].Visible = false;
            dgOds.Columns["IDPosizione"].Visible = false;

            dgOds.Columns["Settore"].Visible = false;
            dgOds.Columns["Operatore"].Visible = false;
            dgOds.Columns["Posizione"].Visible = false;

            dgOds.Columns["Posto"].Visible = false;
            dgOds.Columns["Importo"].Visible = false;
            dgOds.Columns["PercSconto"].Visible = false;
            dgOds.Columns["ImportoSconto"].Visible = false;
            dgOds.Columns["IDPadre"].Visible = false;
            dgOds.Columns["IDOperatore"].Visible = false;
            dgOds.Columns["Marker"].Visible = false;

            //dgOds.Columns["convenzione"].Visible = false;
            dgOds.Columns["riga"].Visible = false;
            dgOds.Columns["colonna"].Visible = false;

            dgOds.Columns["prodotto"].Visible = false;
            dgOds.Columns["accessorio"].Visible = false;
            dgOds.Columns["extra"].Visible = false;
            dgOds.Columns["daltesto"].Visible = false;
            dgOds.Columns["altesto"].Visible = false;



            dgOds.Columns["Posto2"].HeaderText = "Posto";

        }
        private void CompletaAccessori(List<OdsRecord> lista)
        {
            if (lista == null) return;

            foreach (OdsRecord item in lista)
            {
                if (item.IDPadre != 0)
                {
                    OdsRecord padre = lista.Find(x => x.Id == item.IDPadre);
                    if (padre != null)
                    {
                        padre.Accessori += item.Pacchetto + " ";
                        item.Marker = true;
                    }
                }
            }
            lista.RemoveAll(x => x.Marker);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            TipoStampa = "arrivi";
            Elabora();
        }

        private void btnPresenti_Click(object sender, EventArgs e)
        {
            TipoStampa = "presenti";
            Elabora();

        }

        private void btnPartenze_Click(object sender, EventArgs e)
        {
            TipoStampa = "partenze";
            Elabora();
        }

        private void OrdiniDiServizio_Load(object sender, EventArgs e)
        {
            InCaricamento = true;
            TipoStampa = "arrivi";
            cboSettori.DataSource = Program.PuntoVenditaSelezionato.Settori;
            List<Convenzione> convenzioni = Program.ProxyProgramma.Convenzioni.OrderBy(x=> x.Insegna).ToList();
            convenzioni.Insert(0, new Convenzione() { ID = -2, RagSoc1 = "Tutti i supplementi", RagSoc2 = "" });
            convenzioni.Insert(0, new Convenzione() { ID = -1, RagSoc1 = "Tutti gli ombrelloni", RagSoc2 = "" });
            convenzioni.Insert(0, new Convenzione() { ID = 0, RagSoc1 = "*", RagSoc2 = "" });

            cboConvenzioni.DataSource = convenzioni;
            InCaricamento = false;
            Elabora();
        }

        private void cboSettori_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<SettoriBagnini> lista = Program.ClassePerOccupazione.GetListaSettoriBagnini();
            lista = lista.Where(x => x.IDSettore == (cboSettori.SelectedItem as Settore).ID).ToList();
            lista.Insert(0, new SettoriBagnini() { ID = 0, IDSettore = (cboSettori.SelectedItem as Settore).ID, Nominativo = "" });
            cboBagnini.DataSource = lista;
        }

        private void dtaData_ValueChanged(object sender, EventArgs e)
        {
            dgOds.DataSource = null;
            Elabora();
        }

        private void cboBagnini_SelectedIndexChanged(object sender, EventArgs e)
        {
            Elabora();
        }

        private void cboConvenzioni_SelectedIndexChanged(object sender, EventArgs e)
        {
            Elabora();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            SpreadsheetInfo.SetLicense("EGHB-DSLE-P0K9-AV5L");
            var saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "XLS files (*.xls)|*.xls|XLT files (*.xlt)|*.xlt|XLSX files (*.xlsx)|*.xlsx|XLSM files (*.xlsm)|*.xlsm|XLTX (*.xltx)|*.xltx|XLTM (*.xltm)|*.xltm|ODS (*.ods)|*.ods|OTS (*.ots)|*.ots|CSV (*.csv)|*.csv|TSV (*.tsv)|*.tsv|HTML (*.html)|*.html|MHTML (.mhtml)|*.mhtml|PDF (*.pdf)|*.pdf|XPS (*.xps)|*.xps|BMP (*.bmp)|*.bmp|GIF (*.gif)|*.gif|JPEG (*.jpg)|*.jpg|PNG (*.png)|*.png|TIFF (*.tif)|*.tif|WMP (*.wdp)|*.wdp";
            saveFileDialog.FilterIndex = 3;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                var workbook = new ExcelFile();
                var worksheet = workbook.Worksheets.Add(TipoStampa);


                ExtractToDataTableOptions options = new ExtractToDataTableOptions(0, 0, worksheet.Rows.Count);
                options.ExtractDataOptions = ExtractDataOptions.StopAtFirstEmptyRow;
                
 


                // From DataGridView to ExcelFile.
                DataGridViewConverter.ImportFromDataGridView(worksheet, this.dgOds, new ImportFromDataGridViewOptions() { ColumnHeaders = true });
                

                workbook.Save(saveFileDialog.FileName);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ComponentInfo.SetLicense("DEFR-0NDE-HT7P-JZE5");

            Program.VerificaEsistenzaTemplate("TemplateOds.docx");

            var document = DocumentModel.Load(Path.Combine(ParametriGlobali.PathTemplates, "TemplateOds.docx"));


            List<OdsRecord> source = (dgOds.DataSource as List<OdsRecord>);


            DataTable ListaT0 = source.ListToDataTable();
            //DataTable ListaT1 = Lista1.ListToDataTable();

            ListaT0.TableName = "T0";
            //ListaT1.TableName = "T1";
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
                    DataLista = dtaData.Value.ToShortDateString(),
                    ConteggioT0 = source.Count,
                    //ConteggioT1 = Lista1.Count,
                    NomeStampa = $"Ordine di servizio - {TipoStampa}"
                });

            }
            catch (Exception)
            {

            }
            //string nomefile = Program.PrefissoFilePdf() + "_OrdineDiServizio_" + TipoStampa + ".pdf";
            //string pathPdfs = ParametriGlobali.PathPdfs;
            //string pathFile = Path.Combine(pathPdfs, nomefile);
            //document.Save(pathFile, GemBox.Document.SaveOptions.PdfDefault);
            //System.Diagnostics.Process.Start(pathFile);

            Cassa.Stampa.Preview frm = new Stampa.Preview
            {
                Owner = this,
                NomeStampa = $"Ordine di servizio - {TipoStampa}",
                Documento = document
            };
            frm.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            TipoStampa = "scadenze";
            Elabora();

        }
    }
}
