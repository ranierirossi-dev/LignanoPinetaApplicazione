using GemBox.Document;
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

namespace Cassa.Stampa
{
    public partial class Preview : Form
    {
        public string NomeStampa = "";

        private DocumentModel document;

        public DocumentModel Documento 
        {
            get { return document; }
            set { document = value; ShowPrintPreview(); }
        }
 

        public Preview()
        {
            ComponentInfo.SetLicense("DEFR-0NDE-HT7P-JZE5");
            InitializeComponent();
        }

        private void Preview_Load(object sender, EventArgs e)
        {
              
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (this.document == null)
                return;

            PrintDialog printDialog = new PrintDialog() { AllowSomePages = false };
            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                PrinterSettings printerSettings = printDialog.PrinterSettings;
                PrintOptions printOptions = new PrintOptions();
                printOptions.CopyCount = printerSettings.Copies;
                this.document.Print(printerSettings.PrinterName, printOptions);
            }
        }

        private void ShowPrintPreview()
        {
            // Create image for each Word document's page.
            Image[] images = this.CreatePrintPreviewImages();
            int imageIndex = 0;

            // Draw each page's image on PrintDocument for print preview.
            var printDocument = new PrintDocument();
            printDocument.PrintPage += (sender, e) =>
            {
                using (Image image = images[imageIndex])
                {
                    var graphics = e.Graphics;
                    var region = graphics.VisibleClipBounds;

                    // Rotate image if it has landscape orientation.
                    if (image.Width > image.Height)
                        image.RotateFlip(RotateFlipType.Rotate270FlipNone);

                    graphics.DrawImage(image, 0, 0, region.Width, region.Height);
                }

                ++imageIndex;
                e.HasMorePages = imageIndex < images.Length;
            };

            this.PageUpDown.Value = 1;
            this.PageUpDown.Minimum = 1;
            this.PageUpDown.Maximum = images.Length;
            this.printPreview.Document = printDocument;
 
            document.Save(Path.Combine(ParametriGlobali.PathPdfs, Program.PrefissoFilePdf() + "-" + NomeStampa + ".pdf"));
        }

        private Image[] CreatePrintPreviewImages()
        {
            int pageCount = this.document.GetPaginator().Pages.Count;
            var images = new Image[pageCount];

            for (int pageIndex = 0; pageIndex < pageCount; ++pageIndex)
            {
                var imageStream = new MemoryStream();
                var imageOptions = new ImageSaveOptions() { PageNumber = pageIndex };

                this.document.Save(imageStream, imageOptions);
                images[pageIndex] = Image.FromStream(imageStream);
            }

            return images;
        }
        private void PageUpDown_ValueChanged(object sender, EventArgs e)
        {
            this.printPreview.StartPage = (int)this.PageUpDown.Value - 1;
        }
    }
}
