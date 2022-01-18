using System;
using System.Collections.Generic;
using System.Linq;

namespace Repository.Mappa
{
    [Serializable()]
    public class Zona : IEquatable<Zona>, IComparable<Zona>
    {
        public int ID { get; set; }
        public string Descrizione { get; set; }

        public List<Settore> Settori { get; set; }

        public Zona()
        {
            Descrizione = "";
            Settori = new List<Settore>();
        }
        public int CompareTo(Zona other)
        {
            return Descrizione.CompareTo(other.Descrizione);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Zona other)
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
            Zona temp = obj as Zona;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
        public override string ToString()
        {
            return this.Descrizione;
        }
    }
}
