using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.Listini
{
    [Serializable()]
    public class Listino : IEquatable<Listino>, IComparable<Listino>
    {
        public int ID { get; set; }
        public string Descrizione { get; set; }

        public Listino()
        {
            Descrizione = "";
        }
        public int CompareTo(Listino other)
        {
            return Descrizione.CompareTo(other.Descrizione);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Listino other)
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
            Listino temp = obj as Listino;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
        public override string ToString()
        {
            return Descrizione;
        }
    }
}
