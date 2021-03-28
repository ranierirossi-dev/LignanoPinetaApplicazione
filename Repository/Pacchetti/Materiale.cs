using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.Pacchetti
{
    [Serializable()]
    public class Materiale: IEquatable<Materiale>,IComparable<Materiale>
    {
        public int ID { get; set; }
        public string Descrizione { get; set; }

        public Materiale()
        {
            Descrizione = "";
        }
        public int CompareTo(Materiale other)
        {
            return Descrizione.CompareTo(other.Descrizione);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Materiale other)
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
            Materiale temp = obj as Materiale;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
