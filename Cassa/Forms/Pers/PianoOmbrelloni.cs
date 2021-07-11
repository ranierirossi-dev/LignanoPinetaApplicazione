using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Cassa;
using Repository.Mappa;
using Repository.Occupazione;
using Repository.Anagrafiche;

namespace Cassa.Forms.Lsg
{
    public partial class PianoOmbrelloni : Form
    {
        private class PostoTemp
        {
            public string Posto { get; set; }
            public DateTime Dal { get; set; }
            public DateTime Al { get; set; }
            public bool Full { 
                get {
                    int giorni = Al.Date.Subtract(Dal.Date).Days+1;
                    int occupati = Giorni.Count(x => x.Occupato);
                    return (giorni==occupati); 
                } 
            }
            public HashSet<PostoDay> Giorni { get; set; }
        }

        private class PostoDay: IEquatable<PostoDay>
        {
            public DateTime Giorno { get; set; }
            public bool Occupato { get; set; }

            public bool Equals(PostoDay other)
            {
                return Giorno==other.Giorno;
            }
            public override int GetHashCode()
            {
                return base.GetHashCode();
            }
        }

        private Bitmap bmPianoClean;
        private class PostoDisegno
        {
            public string Insegna { get; set; }
            public int Fila { get; set; }
            public int Colonna { get; set; }
            public string Nominativo { get; set; }
            public RectangleF Rettangolo { get; set; }
            public Color Colore { get; set; }

        }
        private class Segmento
        {
            public Pen Pen { get; set; }
            public PointF P1 { get; set; }
            public PointF P2 { get; set; }
        }
        private DateTime mDataIniziale;
        public DateTime DataIniziale 
        { 
            get
            {
                return mDataIniziale;
            }
                
            set
            {
                mDataIniziale = value;
            } 
        }
        public PianoOmbrelloni()
        {
            InitializeComponent();
        }
        private void PianoOmbrelloni_Load(object sender, EventArgs e)
        {
            cboSettori.DisplayMember = "DescrizioneCompleta";
            cboSettori.DataSource = Program.PuntoVenditaSelezionato.Settori;
            dtaDal.Value = DataIniziale;
            dtaAl.Value = DateTime.Today.AddDays(14);
        }
        private void CboSettoriSelectedIndexChanged(object sender, EventArgs e)
        {
            if ((cboSettori.SelectedItem as Settore) == null) return;
            RefreshDati();
        }
        void DisegnaPiano(DateTime dal, DateTime al, Settore s, bool nascondiOccupati)
        {
            int altGiorno = 12;
            int larGiorno = 20;


            List<Posto> listaPostiReali = Program.ProxyProgramma.RepositoryAttivo.RepoMappa.GetPosti(s);

            List<Vendita> listaOccupazione = Program.ClassePerOccupazione.GetOccupazione(dal, al, s);

            /// sequenza di filtro delle occupazioni full periodo
            /// 
            List<PostoTemp> listaPostiDisponibili = new List<PostoTemp>();
            foreach (Posto item in listaPostiReali)
            {
                PostoTemp pt = new PostoTemp()
                {
                    Dal = dal,
                    Al = al,
                    Posto = item.Insegna2,
                    Giorni = new HashSet<PostoDay>()
                };
                List<DettaglioVendita> listaDettagliTemp = new List<DettaglioVendita>();
                foreach (Vendita v in listaOccupazione)
                {
                    foreach (DettaglioVendita d in v.Dettagli.Where(x => x.IsProdotto && x.Riga == item.Riga && x.Colonna == item.Colonna && x.Settore.Equals(item.Settore)))
                    {
                        for (DateTime data = d.Dal; data <= d.Al; data = data.AddDays(1))
                        {
                            if (data >= pt.Dal && data <= pt.Al)
                            {
                                pt.Giorni.Add(new PostoDay() { Giorno = data, Occupato = true });
                            }
                        }
                    }
                }
                listaPostiDisponibili.Add(pt);
            }
            List<PostoTemp> postiFull = listaPostiDisponibili.Where(x => x.Full).ToList();
            List<PostoTemp> postiUtili = listaPostiDisponibili.Where(x => !x.Full).ToList();

            if (nascondiOccupati)
                listaPostiReali.RemoveAll(x => postiFull.Select(y => y.Posto).Contains(x.Insegna2));



            ////////////////////////////////////////////////////////////////////////////////
            //List<Posto> lista = Program.ClassePerOccupazione.GetDisponibilita(dal, al, s);

            Bitmap bmPiano = new Bitmap(((al.Subtract(dal).Days + 1) * larGiorno) + 1, (altGiorno * listaPostiReali.Count) + 1);
            Graphics gPiano = Graphics.FromImage(bmPiano);
            gPiano.Clear(Color.White);


            Bitmap bmPosti = new Bitmap(picPosti.Width, altGiorno * listaPostiReali.Count);
            Graphics gPosti = Graphics.FromImage(bmPosti);
            gPosti.Clear(Color.White);

            Bitmap bmGiorni = new Bitmap(((al.Subtract(dal).Days + 1) * larGiorno)+1, 40);
            Graphics gGiorni = Graphics.FromImage(bmGiorni);
            gGiorni.Clear(Color.White);

            List<PostoDisegno> listaPiano = new List<PostoDisegno>();
            List<PostoDisegno> listaPosti = new List<PostoDisegno>();
            List<PostoDisegno> listaGiorni = new List<PostoDisegno>();
            
            List<Segmento> griglia = new List<Segmento>();
            int numPosto = 0;
            // procedura per la stampa del singolo posto
            foreach (Posto item in listaPostiReali)
            {
                float yR = altGiorno * (numPosto);

                RectangleF rInsegna = new RectangleF() { X = 0, Y = yR, Height = altGiorno, Width = 50 };
                RectangleF rFila = new RectangleF() { X = 50, Y = yR, Height = altGiorno, Width = 20 };
                RectangleF rColonna = new RectangleF() { X = 70, Y = yR, Height = altGiorno, Width = 20 };
                // disegno quello che avanza della immagine con l'occupazione degli ombrelloni
                List<DettaglioVendita> listaDettagli = new List<DettaglioVendita>();
                foreach (Vendita v in listaOccupazione)
                {
                    foreach (DettaglioVendita d in v.Dettagli.Where(x=> x.IsProdotto && x.Riga == item.Riga && x.Colonna== item.Colonna && x.Settore.Equals(item.Settore)))
                    {
                        listaDettagli.Add(d);
                    }
                }
                // aggiungo alla lista dei posti 
                listaPosti.Add(new PostoDisegno() { Fila = item.Riga, Colonna = item.Colonna, Insegna = item.Insegna2, Nominativo = item.Insegna2, Rettangolo = rInsegna });
                listaPosti.Add(new PostoDisegno() { Fila = item.Riga, Colonna = item.Colonna, Insegna = item.Insegna2, Nominativo = item.Riga.ToString(), Rettangolo = rFila });
                listaPosti.Add(new PostoDisegno() { Fila = item.Riga, Colonna = item.Colonna, Insegna = item.Insegna2, Nominativo = item.Colonna.ToString(), Rettangolo = rColonna });
                //intanto inserisco tutte le linee orizzontali per la griglia
                foreach (DettaglioVendita dettaglio in listaDettagli)
                {
                    if ((dettaglio.Al.Subtract(dal).Days) > 0)
                    {
                        float xD = dettaglio.Dal.Subtract(dal).Days * larGiorno;
                        float wD = (dettaglio.Al.Subtract(dettaglio.Dal).Days + 1) * larGiorno;
                        float hD = altGiorno;
                        // aggiungo alla lista della occupazione

                        string testoCliente = "";
                        Color coloreRettangolo = Color.White;

                        if (dettaglio.Vendita.ConvenzioneOperatoreTuristico.ID == 1)
                        {
                            testoCliente = dettaglio.Vendita.NominativoCliente.NominativoCompleto == "privato" ? "" : dettaglio.Vendita.NominativoCliente.NominativoCompleto;
                            if (dettaglio.Vendita.Incassi.Sum(x => x.Importo) == 0 || dettaglio.Vendita.Incassi.Count == 0)
                                coloreRettangolo = Color.OrangeRed;
                            else
                            {
                                if (dettaglio.Vendita.Incassi.Sum(x => x.Importo) != dettaglio.Vendita.TariffaRilevata)
                                {
                                    coloreRettangolo = Color.Orange;
                                }
                                else
                                {
                                    coloreRettangolo = Color.LightGreen;
                                }
                            }
                        }
                        else
                        {
                            Convenzione conv = Program.ProxyProgramma.Convenzioni.Find(x => x.ID == dettaglio.Vendita.ConvenzioneOperatoreTuristico.ID);
                            if (conv != null)
                            {
                                testoCliente = conv.Insegna;
                                coloreRettangolo = conv.Colore;
                            }
                            else
                            {
                                testoCliente = "Convenzione non trovata";
                                coloreRettangolo = Color.Pink;
                            }
                        }

                        PostoDisegno pdis = new PostoDisegno() { Fila = item.Riga, Colonna = item.Colonna, Insegna = item.Insegna, Nominativo = testoCliente, Colore=coloreRettangolo, Rettangolo = new RectangleF(xD, yR, wD, hD) };
                        
                        listaPiano.Add(pdis);
                    }
                }
                numPosto++;
            }

            #region creazione della griglia

            for (int i = 0; i < listaPostiReali.Count+1; i++)
            {
                float yR = altGiorno * i;
                griglia.Add(new Segmento() { P1 = new PointF(0, yR), P2 = new PointF((al.Subtract(dal).Days + 1) * larGiorno, yR) });
            }
            for (DateTime i = dal.AddDays(-1); i <= al; i = i.AddDays(1))
            {
                Segmento si = new Segmento() { P1 = new PointF((i.Subtract(dal).Days + 1) * larGiorno, 0), P2 = new PointF((i.Subtract(dal).Days + 1) * larGiorno, altGiorno * numPosto) };
                griglia.Add(si);
            }

            RectangleF giornoCorrente = new RectangleF(new PointF((DateTime.Today.Date.Subtract(dal).Days) * larGiorno, 0), new SizeF(larGiorno, altGiorno * numPosto));


            foreach (Segmento item in griglia)
            {
                gPiano.DrawLine(Pens.LightGray, item.P1, item.P2);
            }

            #endregion

            #region creazione delle date


            for (DateTime i = dal; i <= al; i = i.AddDays(1))
            {
                PostoDisegno p = new PostoDisegno();
                p.Nominativo = i.ToString("dd");
                p.Rettangolo = new RectangleF() { X = (i.Subtract(dal).Days) * larGiorno, Y = 15, Height = 12, Width = larGiorno };
                listaGiorni.Add(p);

                if (i.DayOfWeek == DayOfWeek.Sunday || i==dal)
                {
                    p = new PostoDisegno();
                    p.Nominativo = i.ToString("MMM");
                    p.Rettangolo = new RectangleF() { X = (i.Subtract(dal).Days) * larGiorno, Y = 0, Height = 12, Width = 7 * larGiorno };
                    listaGiorni.Add(p);
                }
            }

            #endregion
            #region disegno delle occupazioni

            RectangleF[] listaRettangoli = listaPiano.Select<PostoDisegno, RectangleF>(x => { return x.Rettangolo; }).ToArray();
            if (listaRettangoli.Length > 0)
            {
                gPiano.DrawRectangles(Pens.Black, listaRettangoli);
                foreach (PostoDisegno item in listaPiano)
                {
                    gPiano.FillRectangle(new SolidBrush(item.Colore), item.Rettangolo);
                    gPiano.DrawString(item.Nominativo, new Font("Segoa", 8, FontStyle.Regular), new SolidBrush(Color.Black), item.Rettangolo);
                    gPiano.DrawRectangles(Pens.Black, new RectangleF[] { item.Rettangolo });

                }
            }
            gPiano.DrawRectangles(new Pen(Brushes.DarkViolet) {  Width=3 , DashStyle = System.Drawing.Drawing2D.DashStyle.Dot} , new RectangleF[] { giornoCorrente });
            picPiano.SizeMode = PictureBoxSizeMode.AutoSize;
            bmPianoClean = bmPiano;
            picPiano.Image = bmPiano;


            RectangleF[] listaRettangoliPosti = listaPosti.Select<PostoDisegno, RectangleF>(x => { return x.Rettangolo; }).ToArray();
            if (listaRettangoliPosti.Length > 0)
            {
                gPosti.DrawRectangles(Pens.LightGray, listaRettangoliPosti);
                foreach (PostoDisegno item in listaPosti)
                {
                    gPosti.DrawString(item.Nominativo, new Font("Segoa", 8, FontStyle.Regular), Brushes.Black, item.Rettangolo);
                }
            }
            picPosti.SizeMode = PictureBoxSizeMode.AutoSize;
            picPosti.Image = bmPosti;

            
            RectangleF[] listaRettangoliData = listaGiorni.Select<PostoDisegno, RectangleF>(x => { return x.Rettangolo; }).ToArray();
            if (listaRettangoliData.Length > 0)
            {
                gGiorni.DrawRectangles(Pens.Transparent, listaRettangoliData);
                foreach (PostoDisegno item in listaGiorni)
                {
                    gGiorni.DrawString(item.Nominativo, new Font("Segoa", 8, FontStyle.Regular), Brushes.Black, item.Rettangolo);
                }
            }
            picGiorni.SizeMode = PictureBoxSizeMode.AutoSize;
            picGiorni.Image = bmGiorni;
            
            #endregion

            if (DataIniziale != null)
            {
                int start = DataIniziale.Subtract(dal).Days;

                Point origine = picPiano.Location;
                origine.X -= 20 * start;
                picPiano.Location = origine;

                origine = picGiorni.Location;
                origine.X -= 20 * start; // una settimana alla volta
                picGiorni.Location = origine;


            }

        }
        private void dtaDal_ValueChanged(object sender, EventArgs e)
        {
            DataIniziale = dtaDal.Value.Date;
            dtaAl.MinDate = dtaDal.Value.Date;
            dtaAl.MaxDate = dtaDal.Value.Date.AddDays(180);
            RefreshDati();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Point origine = picPiano.Location;
            origine.Y -= splitContainerPiano.Panel2.Height / 3 * 2;
            if (origine.Y < (splitContainerPiano.Panel2.Height - picPiano.Height))
                origine.Y = splitContainerPiano.Panel2.Height - picPiano.Height;

            picPiano.Location = origine;

            origine = picPosti.Location;
            origine.Y -= splitContainerPiano.Panel2.Height / 3 * 2;
            if (origine.Y < (splitContainerPiano.Panel2.Height - picPosti.Height))
                origine.Y = splitContainerPiano.Panel2.Height - picPosti.Height;

            picPosti.Location = origine;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Point origine = picPiano.Location;
            
            origine.Y += splitContainerPiano.Panel2.Height / 3 * 2;
            if (origine.Y > 0) origine.Y = 0;
            picPiano.Location = origine;

            origine = picPosti.Location;
            origine.Y += splitContainerPiano.Panel2.Height / 3 * 2;
            if (origine.Y > 0) origine.Y = 0;
            picPosti.Location = origine;
            
            picPosti.Location = origine;
        }
        private void btnLeft_Click(object sender, EventArgs e)
        {
            Point origine = picPiano.Location;
            origine.X += 20 * 7; // una settimana alla volta
            picPiano.Location = origine;

            origine = picGiorni.Location;
            origine.X += 20 * 7; // una settimana alla volta
            picGiorni.Location = origine;
            
        }
        private void BtnRightClick(object sender, EventArgs e)
        {
            Point origine = picPiano.Location;
            origine.X -= 20 * 7; // una settimana alla volta
            picPiano.Location = origine;
            
            origine = picGiorni.Location;
            origine.X -= 20 * 7; // una settimana alla volta
            picGiorni.Location = origine;
        }
        private void PicGiorniClick(object sender, EventArgs e)
        {
            MouseEventArgs m = e as MouseEventArgs;
            Rectangle r = new Rectangle() { Location = new Point(m.X,0), Size = new Size(3, picPosti.Height) };

            Bitmap b = new Bitmap(picPiano.Image);
            Graphics g = Graphics.FromImage(b);
            g.DrawRectangle(Pens.Blue, r );
            picPiano.Image = b;            

        }
        private void Button1Click1(object sender, EventArgs e)
        {
            picPiano.Image = bmPianoClean;
        }
        private void BtnAggiornaClick(object sender, EventArgs e)
        {
            RefreshDati();
        }
        void RefreshDati()
        {
            picPiano.Location = new Point(0, 0);
            picPosti.Location = new Point(0, 0);
            picGiorni.Location = new Point(0, 0);
            DisegnaPiano(dtaDal.Value.Date, dtaAl.Value.Date, cboSettori.SelectedItem as Settore, chkNascondiOccupati.Checked);
        }

        private void dtaAl_ValueChanged(object sender, EventArgs e)
        {
            DataIniziale = dtaDal.Value.Date;
            dtaAl.MinDate = dtaDal.Value.Date;
            RefreshDati();

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void chkNascondiOccupati_CheckedChanged(object sender, EventArgs e)
        {
            RefreshDati();
        }
    }
}
