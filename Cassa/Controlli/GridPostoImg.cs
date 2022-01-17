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
    public partial class GridPostoImg : UserControl
    {
        private PostoInterno lastMouseOver;
        //private PostoInterno lastSelected;

        private PointF posizioneMouseEffettiva;

        private List<PostoInterno> listaInterna;
        private class PostoInterno
        {
            public bool Selected { get; set; }
            public Posto Posto { get; set; }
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
                    return new RectangleF(new PointF(Rectangle.Left, Rectangle.Top +  (Rectangle.Height / 3 * 2)), new SizeF(Rectangle.Width, Rectangle.Height / 3));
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
            public Posto Posto { get; set; }
            public MouseEventArgs MouseEvent { get; set; }
            public PostoEventArgs()
            {
                Posto = new Posto();
                MouseEvent = new MouseEventArgs(MouseButtons.Left,0,0,0,0);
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
                    if (fileSfondo != null)
                    {
                        bMapContainer = new Bitmap(fileSfondo);
                        ResizeBitmap(bMapContainer, MaxWidth, MaxHeight);
                    }
                    else
                    {
                        bMapContainer = new Bitmap(MaxWidth, MaxHeight);
                    }
                    graph = Graphics.FromImage(bMapContainer);
                }
                return graph;
            }
        }

        public string fileSfondo;

        public Point OrigineDisegnoPosti { get; set; }
        //public Size SizePosti { get; set; }
        ///////////////////////////////////////////////////////////////
        public List<Posto> ListaPosti { get; set; }
        public List<ElementoGrafico> ElementiGrafici { get; set; }
        public List<AbbinamentoPostoConvenzione> AbbinamentiPostoConvenzione { get; set; }
        ///////////////////////////////////////////////////////////////
        public Bitmap ResizeBitmap(Bitmap bmp, int width, int height)
        {
            Bitmap result = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(result))
            {
                g.DrawImage(bmp, 0, 0, width, height);
            }

            return result;
        }

        public int MaxHeight 
        {
            get
            {
                try
                {
                    int maxPosti =100;
                    if (ListaPosti.Count>0)
                        maxPosti = (int)(ListaPosti.Max(x => (x.Origine.Y + x.Dimensioni.Height))+1);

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
                    int maxPosti =100;
                    if (ListaPosti.Count>0)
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



        public Color ColoreLibero = ParametriGlobali.ColoreLibero;

        public Color ColoreOccupato = ParametriGlobali.ColoreOccupato;

        public Color ColorePagato = ParametriGlobali.ColorePagato;

        public Color ColoreParzialmentePagato = ParametriGlobali.ColoreParzialmentePagato;

        public Color ColoreNonPagato = ParametriGlobali.ColoreNonPagato;

        public Color ColorePagatoInternet = ParametriGlobali.ColorePagatoInternet;

        public Color ColoreParzialmentePagatoInternet = ParametriGlobali.ColoreParzialmentePagatoInternet;

        public Color ColoreProvvisoria = ParametriGlobali.ColoreProvvisoria;



        public DateTime DataDaVisualizzare { get; set; }
        public Vendita VenditaDaEvidenziare { get; set; }

        public string TipoInformazione { get; set; }

        public bool OperatoreEsterno { get; set; }
        public Color ColoreOperatore { get; set; }

        public void DrawListaPosti()
        {
            graph = null;
            listaInterna = null;
            listaInterna = new List<PostoInterno>();

            foreach (Posto daDisegnare in ListaPosti)
            {
                try
                {
                    PostoInterno nuovoPostoInterno = new PostoInterno() { Posto = daDisegnare };
                    listaInterna.Add(nuovoPostoInterno);
                    nuovoPostoInterno.Rectangle = new RectangleF(daDisegnare.Origine, daDisegnare.Dimensioni);
                }
                catch (Exception)
                {
                    MessageBox.Show("Errore disegnando il settore", string.Format("Si è verificato un errore perchè ho trovato più di un posto con fila = {0} e colonna {1}",daDisegnare.Riga.ToString(), daDisegnare.Colonna.ToString()));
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
            foreach (Posto daDisegnare in ListaPosti)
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
            foreach (Posto daDisegnare in ListaPosti)
            {
                if (daDisegnare.Colonna == impiantoIniziale)
                {
                    offset = daDisegnare.Origine.X;
                }
            }
            float maxorigine = Int32.MaxValue;
            foreach (Posto daDisegnare in ListaPosti)
            {
                if (daDisegnare.Colonna == impiantoFinale)
                {
                    maxorigine = daDisegnare.Origine.X;
                }
            }


            ListaPosti.RemoveAll(x => x.Colonna < impiantoIniziale);
            ListaPosti.RemoveAll(x => x.Colonna > impiantoFinale);

            if (ElementiGrafici!=null)
                ElementiGrafici.RemoveAll(x => x.Origine.X > maxorigine);
            



            foreach (Posto daDisegnare in ListaPosti)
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

            Color colorePosto = Color.White;

            // 26/04/2016 ore 11

            Posto posto = ListaPosti.Find(x => x.Equals(elemento.Posto));
            if (posto != null)
            {

                Color colore = colorePosto = elemento.Convenzione.Colore;

                if (colore.ToArgb() == 0) colore = Color.Gray;
                //Graph.FillRectangles(new SolidBrush(colore), new RectangleF[] { new RectangleF(posto.Origine, posto.Dimensioni) });

                Pen penna = new Pen(new SolidBrush(colore), 5);

                Graph.DrawRectangles(penna, new RectangleF[] { new RectangleF(posto.Origine, posto.Dimensioni) });
                Graph.DrawRectangles(Pens.Black, new RectangleF[] { new RectangleF(posto.Origine, posto.Dimensioni) });
                
                //if (TipoInformazione.ToLower() == "occupazione")
                //    Graph.DrawString(posto.Insegna, Program.configFile.FontGriglia, Brushes.Black, new RectangleF(posto.Origine, posto.Dimensioni), formato);
                //if (TipoInformazione.ToLower() == "presenze")
                //    Graph.DrawString(GetTestoBagnini(posto), Program.configFile.FontGriglia, Brushes.Black, new RectangleF(posto.Origine, posto.Dimensioni), formato);
            }
        }

        void DrawSinglePlace(PostoInterno postoInterno)
        {
            using (Pen pen = new Pen(Color.Gray, 1))
            {
                if (postoInterno.Posto.Occupato)
                #region Disegno posto occupato
                {
                    if (postoInterno.Posto.VenditaAssegnata.ConvenzioneOperatoreTuristico.ID == 1)
                    #region Sezione disegno posto Privati
                    {
                        Vendita v = postoInterno.Posto.VenditaAssegnata;

                        if (v.TotaleDaPagare == 0 && v.TotaleIncassi==0 && v.TotaleNetto==0)
                        {
                            Graph.FillRectangles(new SolidBrush(ColorePagato), new RectangleF[] { postoInterno.Rectangle });
                        }
                        if (v.TotaleDaPagare<=0 && v.TotaleIncassi > 0)
                        {
                            Graph.FillRectangles(new SolidBrush(ColorePagato), new RectangleF[] { postoInterno.Rectangle });
                        }
                        if (v.TotaleDaPagare>0 && v.TotaleIncassi>0)
                        {
                            Graph.FillRectangles(new SolidBrush(ColoreParzialmentePagato), new RectangleF[] { postoInterno.Rectangle });
                        }
                        if (v.TotaleIncassi == 0 && v.TotaleDaPagare>0)
                        {
                            Graph.FillRectangles(new SolidBrush(ColoreNonPagato), new RectangleF[] { postoInterno.Rectangle });
                        }

                        var dv = postoInterno.Posto.VenditaAssegnata.Dettagli.Where(x => x.Dal <= DataDaVisualizzare && x.Al >= DataDaVisualizzare).ToList();
                        if (dv != null)
                        {
                            if (dv.Count == 0)
                            {
                                // IL POSTO E' OCCUPATO MA NON E' DATO SAPERE QUALE SIA LA VENDITA ASSEGNATA
                                Graph.FillRectangles(new SolidBrush(ColoreOccupato), new RectangleF[] { postoInterno.Rectangle });
                            }
                        }

                        /// UTILIZZO DEL COLORE DELL'OPERATORE ESTERNO
                        /// 
                        if (v.OperatoreCassa.OperatoreEsterno)
                        {
                            Graph.FillRectangles(new SolidBrush(v.OperatoreCassa.Colore), new RectangleF[] { postoInterno.Rectangle });
                        }
                        /// se sta lavorando un operatore esterno, allora marco tutti in grigio tranne i suoi
                        /// 
                        if (Program.OperatoreAttivo.OperatoreEsterno)
                        {
                            if (!v.OperatoreCassa.Equals(Program.OperatoreAttivo))
                            {
                                Graph.FillRectangles(new SolidBrush(Color.Gray), new RectangleF[] { postoInterno.Rectangle });
                            }
                        }
                    }
                    #endregion
                    else
                    #region Sezione disegno delle convenzioni
                    {
                        Convenzione conv = Program.ProxyProgramma.Convenzioni.Find(x => x.ID == postoInterno.Posto.VenditaAssegnata.ConvenzioneOperatoreTuristico.ID);
                        if (conv != null)
                        {
                            #region Ricerca/Aggiunta della convenzione Internet
                            Convenzione convInternet = Program.ProxyProgramma.Convenzioni.Find(x => x.Insegna.ToLower() == "internet");
                            if (convInternet == null)
                            {
                                Convenzione c = new Convenzione()
                                {
                                    Insegna = "Internet",
                                    RagSoc1 = "Internet",
                                    RagSoc2 = "",
                                    Colore = Color.Fuchsia
                                };
                                Program.ProxyProgramma.RepositoryAttivo.RepoAna.Save(c);
                                Program.ProxyProgramma.Convenzioni.Add(c);
                                convInternet = c;
                            }
                            #endregion
                            #region Disegno del posto se venduto Internet
                            if (postoInterno.Posto.VenditaAssegnata.ConvenzioneOperatoreTuristico.ID == convInternet.ID)
                            {
                                // COLORAZIONE PER VENDITA INTERNET INTERNET
                                Vendita v = postoInterno.Posto.VenditaAssegnata;
                                if (v.Saldata)
                                {
                                    Graph.FillRectangles(new SolidBrush(ColorePagatoInternet), new RectangleF[] { postoInterno.Rectangle });
                                }
                                else
                                {
                                    Graph.FillRectangles(new SolidBrush(ColoreParzialmentePagatoInternet), new RectangleF[] { postoInterno.Rectangle });
                                }
                            }
                            #endregion
                            else
                            #region Disegno posto convenzione normale
                            {
                                Graph.FillRectangles(new SolidBrush(conv.Colore), new RectangleF[] { postoInterno.Rectangle });
                            }
                            #endregion
                        }
                        else
                        {
                            Graph.FillRectangles(new SolidBrush(Color.Pink), new RectangleF[] { postoInterno.Rectangle });
                        }
                    }
                    #endregion
                }
                #endregion
                else
                #region Disegno posto libero
                {
                    Graph.FillRectangles(Brushes.White, new RectangleF[] { postoInterno.Rectangle });
                }
                #endregion

                StringFormat formato = new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                if (TipoInformazione.ToLower() == "nomi")
                {
                    Font fData = new System.Drawing.Font("Arial", 8);
                    StringFormat formatoInsegna = new StringFormat() { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near };
                    StringFormat formatoData = new StringFormat() { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near };
                    StringFormat formatoNome = new StringFormat() { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near };

                    if (postoInterno.Posto.VenditaAssegnata.ID != 0)
                    {
                        Graph.DrawString(postoInterno.Posto.VenditaAssegnata.NominativoCliente.NominativoCompleto, fData, Brushes.Black, postoInterno.HalfBottom, formatoNome);
                        Graph.DrawString(postoInterno.Posto.VenditaAssegnata.Al.ToString("dd/MM"), fData, Brushes.Black, postoInterno.HalfTop, formatoData);
                    }
                    Graph.DrawString(postoInterno.Posto.Insegna, Program.configFile.FontGriglia, Brushes.Black, postoInterno.HalfTop, formatoInsegna);
                }
                if (TipoInformazione.ToLower() == "presenze")
                {
                    Graph.DrawString(GetTestoBagnini(postoInterno.Posto), Program.configFile.FontGriglia, Brushes.Black, postoInterno.Rectangle, formato);
                }

                if (TipoInformazione.ToLower() == "occupazione")
                {
                    Graph.DrawString(postoInterno.Posto.Insegna, Program.configFile.FontGriglia, Brushes.Black, postoInterno.Rectangle, formato);
                }

                Graph.DrawRectangles(pen, new RectangleF[] { postoInterno.Rectangle });
            }
        }

        private string GetTestoBagnini(Posto p)
        {
            if (p.Occupato)
            {
                int lettini = 0;
                int sdraio = 0;
                // RILEVO LETTINI E SDRAIO DAL TIPO DI SERVIZIO IN QUELLA DATA
                var dettaglio = p.VenditaAssegnata.DettagliIsProdotto.Where(x => x.Dal <= DataDaVisualizzare && x.Al >= DataDaVisualizzare).ToList();
                if (dettaglio != null)
                {
                    if (dettaglio.Count != 0)
                    {
                        switch (dettaglio[0].Pacchetto.Sigla.ToLower())
                        {
                            case "oll":
                                lettini = 2; sdraio = 0; break;
                            case "ols":
                                lettini = 1; sdraio = 1; break;
                            case "oss":
                                lettini = 0; sdraio = 2; break;
                            case "oza":
                                lettini = 2; sdraio = 0; break;
                            case "gaz":
                                lettini = 3; sdraio = 0; break;
                            default:
                                break;
                        }
                        var supplementi = p.VenditaAssegnata.DettagliIsAccessorio.Where(x => x.Dal <= DataDaVisualizzare && x.Al >= DataDaVisualizzare).ToList();
                        foreach (DettaglioVendita supp in supplementi)
                        {
                            switch (supp.Pacchetto.Sigla.ToLower())
                            {
                                case "s":
                                    sdraio += 1; break;
                                case "l":
                                    lettini += 1; break;
                                default:
                                    break;
                            }
                        }
                    }

                }
                return lettini.ToString() + "-" + sdraio.ToString();
            }

            return "";
        }

        void DrawElementoGrafico(ElementoGrafico elemento)
        {
            Font f = Program.configFile.FontGriglia;

            using (Pen pen = new Pen(Color.Gray, (float)0.1))
            {
                Color colore = elemento.BackGroundColor;

                if (colore.ToArgb() == 0) colore = Color.LightGray;

                Graph.FillRectangles(new SolidBrush(colore), new RectangleF[] { elemento.Rectangle });
                StringFormat sf = new StringFormat() { Alignment= StringAlignment.Center, LineAlignment= StringAlignment.Center, Trimming= StringTrimming.EllipsisCharacter };
                Graph.DrawString(elemento.Insegna, f, Brushes.Black, elemento.Rectangle, sf);
                Graph.DrawRectangles(pen, new RectangleF[] { elemento.Rectangle });
            }
        }

        public GridPostoImg()
        {
            InitializeComponent();
        }

        private void ContainerMouseMove(object sender, MouseEventArgs e)
        {
            PointF punto = new PointF(e.X,e.Y);
            posizioneMouseEffettiva = punto;
            PostoInterno item = GetOmbrelloneFromPointF(punto);
            lastMouseOver = item;
            if (item != null)
            {
                if (MouseMove != null)
                    MouseMove(this, new PostoEventArgs() { Posto = item.Posto, MouseEvent=e });
            }

        }

        private PostoInterno GetOmbrelloneFromPointF(PointF punto)
        {
            foreach (PostoInterno item in listaInterna)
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
                if (lastMouseOver!=null)
                    MouseClick(this, new PostoEventArgs() { Posto = lastMouseOver.Posto, MouseEvent = e });
        }

        private void GridPostoImg_Load(object sender, EventArgs e)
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
            pd.PrintPage+=PdPrintPage;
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
    }
}
