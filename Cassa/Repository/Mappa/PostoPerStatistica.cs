using Repository.Listini;
using Repository.Pacchetti;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Mappa
{
    [Serializable()]
    public class PostoPerStatistica
    {
        
        public int ID { get; set; }
        public Posizione Posizione { get; set; }
        public Settore Settore { get; set; }
        public Pacchetto PacchettoPredefinito { get; set; }
        public int Riga { get; set; }
        public int Colonna { get; set; }
        public string Insegna { get; set; }
        public PointF Origine { get; set; }
        public SizeF Dimensioni { get; set; }

        public decimal Valore { get; set; }
        public string FormatValore { get; set; }

        public decimal Valore2 { get; set; }
        public string FormatValore2 { get; set; }

        public Color BackColor { get; set; }



        public string InsegnaConImpianto
        {

            get { return "I." + Colonna.ToString() + " (" + Insegna + ")"; }
        }

        public PostoPerStatistica()
        {
            Posizione = new Posizione();
            Settore = new Settore();
            PacchettoPredefinito = new Pacchetto();
            Insegna = "";
            Origine = new PointF();
            Dimensioni = new SizeF();
            FormatValore = "0";
            FormatValore2 = "n2";
        }

        public int CompareTo(PostoPerStatistica other)
        {
            return Riga.CompareTo(other.Riga);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(PostoPerStatistica other)
        {
            if (ReferenceEquals(null, other))
            {
                return false;
            }
            if (ReferenceEquals(this, other))
            {
                return true;
            }
            return this.Settore.Equals(other.Settore) && Riga.Equals(other.Riga) && Colonna.Equals(other.Colonna);
        }

        public override bool Equals(object obj)
        {
            PostoPerStatistica temp = obj as PostoPerStatistica;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }

    }
}
