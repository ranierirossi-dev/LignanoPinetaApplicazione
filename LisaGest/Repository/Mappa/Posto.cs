using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using Repository.Anagrafiche;
using Repository.Listini;
using Repository.Occupazione;
using Repository.Pacchetti;

namespace Repository.Mappa
{
    [Serializable()]
    public class Posto : IEquatable<Posto>, IComparable<Posto>
    {
        
        public int ID { get; set; }
        public Posizione Posizione { get; set; }
        public Settore Settore { get; set; }
        public Pacchetto PacchettoPredefinito { get; set; }
        public Bagnino BagninoPredefinito { get; set; }
        public Convenzione ConvenzionePredefinita { get; set; }


        public int Riga { get; set; }
        public int Colonna { get; set; }
        public int RigaInternet { get; set; }
        public int ColonnaInternet { get; set; }
        public string Insegna { get; set; }
        public string Insegna2 { get; set; }
        public bool Visibile { get; set; }
        public PointF Origine { get; set; }
        public SizeF Dimensioni { get; set; }

        public string InsegnaConImpianto 
        {

            get { return "I." + Colonna.ToString() + " (" + Insegna2 + ")"; }
        }

        /// <summary>
        /// proprieta gestita solo on the fly per l'occupazione
        /// </summary>
        public bool Occupato { get; set; }

        /// <summary>
        /// proprieta gestita solo on the fly per l'occupazione
        /// </summary>
        public Vendita VenditaAssegnata { get; set; }

        public Posto()
        {
            Posizione = new Posizione();
            Settore = new Settore();
            PacchettoPredefinito = new Pacchetto();
            Insegna = "";
            VenditaAssegnata = new Vendita();
            Origine = new PointF();
            Dimensioni = new SizeF();
            BagninoPredefinito = new Bagnino();
            ConvenzionePredefinita = new Convenzione();
            
        }

        public int CompareTo(Posto other)
        {
            return Riga.CompareTo(other.Riga);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Posto other)
        {
            if (ReferenceEquals(null, other))
            {
                return false;
            }
            if (ReferenceEquals(this, other))
            {
                return true;
            }
            //return this.Settore.Equals(other.Settore) && Riga.Equals(other.Riga) && Colonna.Equals(other.Colonna);
            return this.Settore.Equals(other.Settore) && Insegna2.Equals(other.Insegna2);
        }

        public override bool Equals(object obj)
        {
            Posto temp = obj as Posto;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }

        public PostoPerStatistica ClonePerStatistica()
        {
            Type type = this.GetType();
            PostoPerStatistica r = new PostoPerStatistica
            {
                Colonna = Colonna,
                Dimensioni = Dimensioni,
                FormatValore = "",
                ID = ID,
                Insegna = Insegna,
                Origine = Origine,
                PacchettoPredefinito = PacchettoPredefinito,
                Posizione = Posizione,
                Riga = Riga,
                Settore = Settore,
                Valore = 0
            };
            return r;
        }


    }
}
