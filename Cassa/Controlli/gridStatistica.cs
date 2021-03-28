using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repository.Mappa;
using Repository.Occupazione;
using Repository.Anagrafiche;
using System.Diagnostics;

namespace Cassa
{
    public partial class gridStatistica : UserControl
    {

        public gridStatistica()
        {
            InitializeComponent();
        }


        public Point OrigineDisegnoPosti { get; set; }

        private PostoStatistica lastMouseOver;
        //private PostoInterno lastSelected;

        private PointF posizioneMouseEffettiva;

        private List<PostoStatistica> listaInterna;
        public class PostoStatistica
        {
            public PostoPerStatistica Posto { get; set; }
            public RectangleF Rectangle { get; set; }
            public RectangleF Header
            {
                get
                {
                    return new RectangleF(Rectangle.Location, new SizeF(Rectangle.Width, Rectangle.Height / 3));
                }
            }
            public RectangleF Body
            {
                get
                {
                    return new RectangleF(new PointF(Rectangle.Left, Rectangle.Top + (Rectangle.Height / 3)), new SizeF(Rectangle.Width, Rectangle.Height / 3));
                }
            }
            public RectangleF Footer
            {
                get
                {
                    return new RectangleF(new PointF(Rectangle.Left, Rectangle.Top + (Rectangle.Height / 3 * 2)), new SizeF(Rectangle.Width, Rectangle.Height / 3));
                }
            }
            public RectangleF HalfTop
            {
                get
                {
                    return new RectangleF(Rectangle.Location, new SizeF(Rectangle.Width, Rectangle.Height / 2));
                }
            }
            public RectangleF HalfBottom
            {
                get
                {
                    return new RectangleF(new PointF(Rectangle.Left, Rectangle.Top + (Rectangle.Height / 2)), new SizeF(Rectangle.Width, Rectangle.Height / 2));
                }
            }
            public Color BorderColor { get; set; }
        }

        public class PostoEventArgs : EventArgs
        {
            public PostoPerStatistica Posto { get; set; }
            public MouseEventArgs MouseEvent { get; set; }
            public PostoEventArgs()
            {
                Posto = new PostoPerStatistica();
                MouseEvent = new MouseEventArgs(MouseButtons.Left, 0, 0, 0, 0);
            }
        }

        public new event EventHandler<PostoEventArgs> MouseMove;

        public new event EventHandler<PostoEventArgs> MouseClick;

        private Graphics graph;

        private Bitmap bMapContainer;
        public Graphics Graph
        {
            get
            {
                if (graph == null)
                {
                    bMapContainer = new Bitmap(MaxWidth, MaxHeight);
                    graph = Graphics.FromImage(bMapContainer);
                }
                return graph;
            }
        }

        
        ///////////////////////////////////////////////////////////////
        public List<PostoPerStatistica> ListaPosti { get; set; }
        public List<ElementoGrafico> ElementiGrafici { get; set; }
        public List<AbbinamentoPostoConvenzione> AbbinamentiPostoConvenzione { get; set; }
        ///////////////////////////////////////////////////////////////
        public int MaxHeight
        {
            get
            {
                try
                {
                    int maxPosti = 100;
                    if (ListaPosti.Count > 0)
                        maxPosti = (int)(ListaPosti.Max(x => (x.Origine.Y + x.Dimensioni.Height)) + 1);

                    int maxGrafica = 100;
                    if (ElementiGrafici != null)
                    {

                        if (ElementiGrafici.Count > 0)
                            maxGrafica = (int)(ElementiGrafici.Max(x => (x.Origine.Y + x.Dimensioni.Height)) + 1);
                    }
                    return Math.Max(maxPosti, maxGrafica);
                }
                catch (Exception)
                {
                    return 0;
                }
            }
        }
        public int MaxWidth
        {
            get
            {
                try
                {
                    int maxPosti = 100;
                    if (ListaPosti.Count > 0)
                        maxPosti = (int)(ListaPosti.Max(x => (x.Origine.X + x.Dimensioni.Width)) + 1);

                    int maxGrafica = 100;

                    if (ElementiGrafici != null)
                    {
                        if (ElementiGrafici.Count > 0)
                            maxGrafica = (int)(ElementiGrafici.Max(x => (x.Origine.X + x.Dimensioni.Width)) + 1);
                    }
                    return Math.Max(maxPosti, maxGrafica);
                }
                catch (Exception)
                {
                    return 0;
                }
            }
        }


        public DateTime DataDaVisualizzare { get; set; }
        public Vendita VenditaDaEvidenziare { get; set; }

        public string TipoInformazione { get; set; }

        public void DrawListaPosti()
        {
            graph = null;
            listaInterna = null;
            listaInterna = new List<PostoStatistica>();

            foreach (PostoPerStatistica daDisegnare in ListaPosti)
            {
                try
                {
                    PostoStatistica nuovoPostoInterno = new PostoStatistica() { Posto = daDisegnare };
                    nuovoPostoInterno.Posto = daDisegnare;
                    listaInterna.Add(nuovoPostoInterno);
                    nuovoPostoInterno.Rectangle = new RectangleF(daDisegnare.Origine, daDisegnare.Dimensioni);
                }
                catch (Exception)
                {
                    MessageBox.Show("Errore disegnando il settore", string.Format("Si è verificato un errore perchè ho trovato più di un posto con fila = {0} e colonna {1}", daDisegnare.Riga.ToString(), daDisegnare.Colonna.ToString()));
                    throw;
                }
            }

            listaInterna.ForEach(x => {
                DrawSinglePlace(x);
            });

            DrawGrafica();
            container.SizeMode = PictureBoxSizeMode.AutoSize;
            container.Image = bMapContainer;
        }

        public void DrawListaPosti(PointF nuovaOrigine)
        {
            foreach (PostoPerStatistica daDisegnare in ListaPosti)
            {
                try
                {
                    daDisegnare.Origine = new PointF() { X = daDisegnare.Origine.X + nuovaOrigine.X, Y = daDisegnare.Origine.Y + nuovaOrigine.Y };
                }
                catch (Exception)
                {
                    MessageBox.Show("Errore disegnando il settore", string.Format("Si è verificato un errore perchè ho trovato più di un posto con fila = {0} e colonna {1}", daDisegnare.Riga.ToString(), daDisegnare.Colonna.ToString()));
                    throw;
                }
            }
            foreach (ElementoGrafico item in ElementiGrafici)
            {
                switch (item.TipoElemento.ToLower())
                {
                    case "file":
                        item.Origine = new PointF() { X = item.Origine.X, Y = item.Origine.Y + nuovaOrigine.Y };
                        break;
                    case "impianti":
                        item.Origine = new PointF() { X = item.Origine.X + nuovaOrigine.X, Y = item.Origine.Y };
                        break;
                    default:
                        item.Origine = new PointF() { X = item.Origine.X + nuovaOrigine.X, Y = item.Origine.Y + nuovaOrigine.Y };
                        break;
                }
            }
            DrawListaPosti();
        }

        public void DrawListaPosti(int impiantoIniziale, int impiantoFinale = 1000)
        {
            float offset = 0;
            foreach (PostoPerStatistica daDisegnare in ListaPosti)
            {
                if (daDisegnare.Colonna == impiantoIniziale)
                {
                    offset = daDisegnare.Origine.X;
                }
            }
            float maxorigine = Int32.MaxValue;
            foreach (PostoPerStatistica daDisegnare in ListaPosti)
            {
                if (daDisegnare.Colonna == impiantoFinale)
                {
                    maxorigine = daDisegnare.Origine.X;
                }
            }


            ListaPosti.RemoveAll(x => x.Colonna < impiantoIniziale);
            ListaPosti.RemoveAll(x => x.Colonna > impiantoFinale);

            if (ElementiGrafici != null)
                ElementiGrafici.RemoveAll(x => x.Origine.X > maxorigine);




            foreach (PostoPerStatistica daDisegnare in ListaPosti)
            {
                try
                {
                    daDisegnare.Origine = new PointF() { X = daDisegnare.Origine.X - offset, Y = daDisegnare.Origine.Y };
                }
                catch (Exception)
                {
                    MessageBox.Show("Errore disegnando il settore", string.Format("Si è verificato un errore perchè ho trovato più di un posto con fila = {0} e colonna {1}", daDisegnare.Riga.ToString(), daDisegnare.Colonna.ToString()));
                    throw;
                }
            }

            if (ElementiGrafici != null)
            {
                foreach (ElementoGrafico item in ElementiGrafici)
                {
                    switch (item.TipoElemento.ToLower())
                    {
                        case "file":
                            item.Origine = new PointF() { X = item.Origine.X, Y = item.Origine.Y };
                            break;
                        case "impianti":
                            item.Origine = new PointF() { X = item.Origine.X - offset, Y = item.Origine.Y };
                            break;
                        default:
                            item.Origine = new PointF() { X = item.Origine.X - offset, Y = item.Origine.Y };
                            break;
                    }
                }
            }


            DrawListaPosti();
        }

        private void DrawGrafica()
        {
            if (ElementiGrafici != null)
            {

                foreach (ElementoGrafico item in ElementiGrafici)
                {
                    DrawElementoGrafico(item);
                }
            }
        }

        public void DrawAbbinamenti()
        {
            foreach (AbbinamentoPostoConvenzione item in AbbinamentiPostoConvenzione)
            {
                DrawAbbinamento(item);
            }
        }

        void DrawAbbinamento(AbbinamentoPostoConvenzione elemento)
        {
            StringFormat formato = new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            PostoPerStatistica posto = ListaPosti.Find(x => x.Equals(elemento.Posto));
            if (posto != null)
            {
                Color colore = elemento.Convenzione.Colore;
                if (colore.ToArgb() == 0) colore = Color.Gray;

                //Graph.FillRectangles(new SolidBrush(colore), new RectangleF[] { new RectangleF(posto.Origine, posto.Dimensioni) });

                Pen penna = new Pen(new SolidBrush(colore), 5);

                Graph.DrawRectangles(penna, new RectangleF[] { new RectangleF(posto.Origine, posto.Dimensioni) });
                Graph.DrawRectangles(Pens.Black, new RectangleF[] { new RectangleF(posto.Origine, posto.Dimensioni) });
            }
        }

        void DrawSinglePlace(PostoStatistica postoInterno)
        {
            using (Pen pen = new Pen(Color.Black, 1))
            {
                Graph.FillRectangles(new SolidBrush(postoInterno.Posto.BackColor), new RectangleF[] { postoInterno.Rectangle });
                StringFormat formato = new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                Graph.DrawString(postoInterno.Posto.Valore.ToString(postoInterno.Posto.FormatValore), Program.configFile.FontGriglia, Brushes.Black, postoInterno.Rectangle, formato);
                Graph.DrawRectangles(pen, new RectangleF[] { postoInterno.Rectangle });
            }
        }

        void DrawElementoGrafico(ElementoGrafico elemento)
        {
            Font f = Program.configFile.FontGriglia;

            using (Pen pen = new Pen(Color.Gray, (float)0.1))
            {
                Color colore = elemento.BackGroundColor;

                if (colore.ToArgb() == 0) colore = Color.LightGray;

                Graph.FillRectangles(new SolidBrush(colore), new RectangleF[] { elemento.Rectangle });
                StringFormat sf = new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
                Graph.DrawString(elemento.Insegna, f, Brushes.Black, elemento.Rectangle, sf);
                Graph.DrawRectangles(pen, new RectangleF[] { elemento.Rectangle });
            }
        }

        private void ContainerMouseMove(object sender, MouseEventArgs e)
        {
            PointF punto = new PointF(e.X, e.Y);
            posizioneMouseEffettiva = punto;
            PostoStatistica item = GetOmbrelloneFromPointF(punto);
            lastMouseOver = item;
            if (item != null)
            {
                if (MouseMove != null)
                    MouseMove(this, new PostoEventArgs() { Posto = item.Posto, MouseEvent = e });
            }

        }

        private PostoStatistica GetOmbrelloneFromPointF(PointF punto)
        {
            foreach (PostoStatistica item in listaInterna)
            {
                if (item.Rectangle.Contains(punto))
                {
                    return item;
                }
            }
            return null;
        }

        private void ContainerMouseClick(object sender, MouseEventArgs e)
        {
            if (MouseClick != null)
                if (lastMouseOver != null)
                    MouseClick(this, new PostoEventArgs() { Posto = lastMouseOver.Posto, MouseEvent = e });
        }

        private void gridStatistica_Load(object sender, EventArgs e)
        {

        }

        private void container_Click(object sender, EventArgs e)
        {

        }


        #region stampamappa ridimensionata al foglio
        public void StampaMappa(string settore, DateTime data)
        {
            settoreStampaMappa = settore;
            dataStampaMappa = data;
            PrintImage(container.Image);
        }

        //This code will print a 27 cm X 18 cm image at Left = 2.54 cm, Top  = 2.54 cm on landscape paper.
        Image bmIm;
        string settoreStampaMappa = "";
        DateTime dataStampaMappa;
        private void PrintImage(Image img)
        {
            bmIm = img;

            PrintDocument pd = new PrintDocument();
            //pd.OriginAtMargins = true;
            pd.DefaultPageSettings.Landscape = true;
            pd.PrintPage += PdPrintPage;
            pd.Print();
        }

        void PdPrintPage(object sender, PrintPageEventArgs e)
        {
            double cmToUnits = 100 / 2.54;

            e.Graphics.DrawString(settoreStampaMappa + " - " + dataStampaMappa.ToShortDateString() + " stampato il : " + DateTime.Now.ToString(), new Font("Arial", 10), Brushes.Black, (int)cmToUnits * 1, (int)cmToUnits * 1);

            int larPagina = (int)(cmToUnits * 26.5);
            int altPagina = (int)(cmToUnits * 18);

            int larghezza = bmIm.Width;
            int altezza = bmIm.Height;

            larghezza = larghezza > larPagina ? larPagina : larghezza;
            altezza = altezza > altPagina ? altPagina : altezza;

            e.Graphics.DrawImage(bmIm, (int)cmToUnits * 1, (int)(cmToUnits * 1.5), larghezza, altezza);
        }
        #endregion

        #region stampamappa ridimensionata al foglio
        public void StampaMappaNonRidimensionata(string settore, DateTime data)
        {
            settoreStampaMappa = settore;
            dataStampaMappa = data;
            PrintImageNonRidimensionata(container.Image);
        }

        //This code will print a 27 cm X 18 cm image at Left = 2.54 cm, Top  = 2.54 cm on landscape paper.
        private void PrintImageNonRidimensionata(Image img)
        {
            bmIm = img;

            PrintDocument pd = new PrintDocument();
            //pd.OriginAtMargins = true;
            pd.DefaultPageSettings.Landscape = true;
            pd.PrintPage += PdPrintPageNonRidimensionata;

            Bitmap bit = new Bitmap(bmIm);
            double cmToUnits = 100 / 2.54;
            int larPagina = (int)(cmToUnits * 26.5);
            int altPagina = (int)(cmToUnits * 18);

            for (int i = 0; i < bit.Width; i = i + larPagina)
            {
                Rectangle r = new Rectangle(i, 0, larPagina > (bit.Width - i) ? bit.Width - i : larPagina, bit.Height);
                bmIm = bit.Clone(r, bit.PixelFormat);
                pd.Print();
            }

        }

        void PdPrintPageNonRidimensionata(object sender, PrintPageEventArgs e)
        {
            double cmToUnits = 100 / 2.54;

            e.Graphics.DrawString(settoreStampaMappa + " - " + dataStampaMappa.ToShortDateString() + " stampato il : " + DateTime.Now.ToString(), new Font("Arial", 10), Brushes.Black, (int)cmToUnits * 1, (int)cmToUnits * 1);

            //int larPagina = (int)(cmToUnits * 26.5);
            //int altPagina = (int)(cmToUnits * 18);

            //int larghezza = bmIm.Width;
            //int altezza = bmIm.Height;

            //larghezza = larghezza > larPagina ? larPagina : larghezza;
            //altezza = altezza > altPagina ? altPagina : altezza;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.DrawImage(bmIm, (int)cmToUnits * 1, (int)(cmToUnits * 1.5));

        }
        #endregion

        private void container_Click_1(object sender, EventArgs e)
        {

        }
    }
}
