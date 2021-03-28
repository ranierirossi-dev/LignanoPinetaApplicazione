using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.Listini
{
    [Serializable()]
    public class Posizione:IEquatable<Posizione>,IComparable<Posizione>
    {
        public int ID { get; set; }
        public string Sigla { get; set; }
        public string Descrizione { get; set; }

        public Posizione()
        {
            Sigla = "";
            Descrizione = "";
        }
        public int CompareTo(Posizione other)
        {
            return Sigla.CompareTo(other.Sigla);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Posizione other)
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
            Posizione temp = obj as Posizione;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
        public override string ToString()
        {
            return Sigla;
        }
    }
}
