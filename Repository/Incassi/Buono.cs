using System;
using System.Linq;

namespace Repository.Incassi
{
    [Serializable()]
    public class Buono : IEquatable<Buono>, IComparable<Buono>
    {
        public int ID { get; set; }
        public string Codice { get; set; }
        public decimal Importo { get; set; }
        public DateTime DataRegistrazione { get; set; }
        public bool Utilizzato { get; set; }
        public DateTime DataUtilizzo { get; set; }

        public Buono()
        {
            Codice = "";
            DataRegistrazione = DateTime.Now;
            Utilizzato = false;
            DataUtilizzo = new DateTime(1899, 12, 31);
        }
        public int CompareTo(Buono other)
        {
            return Codice.CompareTo(other.Codice);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Buono other)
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
            Buono temp = obj as Buono;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }

        public override string ToString()
        {
            return Codice + "(" +  Importo.ToString("n2") + ")";
        }
    }
}
