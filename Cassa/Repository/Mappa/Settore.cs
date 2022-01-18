using System;

namespace Repository.Mappa
{
    [Serializable()]
    public class Settore : IEquatable<Settore>,IComparable<Settore>
    {
        public int ID { get; set; }
        public Zona Zona { get; set; }
        public string Descrizione { get; set; }
        public int Righe { get; set; }
        public int Colonne { get; set; }

        public int RigheInternet { get; set; }
        public int ColonneInternet { get; set; }

        public PointD P1 { get; set; }
        public PointD P2 { get; set; }
        public PointD P3 { get; set; }
        public PointD P4 { get; set; }

        public int MqCalpestabili { get; set; }
        public decimal MqPaxCovid { get; set; }



        public string DescrizioneCompleta 
        {
            get 
            {
                return Zona.Descrizione + " - " + Descrizione;
            }
        }

        public Settore()
        {
            Zona = new Zona();
            Descrizione = "";

            P1 = new PointD(0, 0);
            P2 = new PointD(0, 0);
            P3 = new PointD(0, 0);
            P4 = new PointD(0, 0);
        }

        public int CompareTo(Settore other)
        {
            return Descrizione.CompareTo(other.Descrizione);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Settore other)
        {
            if (ReferenceEquals(null, other))
            {
                return false;
            }
            if (ReferenceEquals(this, other))
            {
                return true;
            }
            return this.ID == other.ID;
        }

        public override bool Equals(object obj)
        {
            Settore temp = obj as Settore;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }

        public override string ToString()
        {
            return this.DescrizioneCompleta;
        }
    }
}
