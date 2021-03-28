using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.Listini
{
    [Serializable()]
    public class Periodi : IEquatable<Periodi>, IComparable<Periodi>
    {
        public int ID { get; set; }
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }
        public Stagionalita Stagionalita { get; set; }

        public Periodi()
        {
            Dal = new DateTime(1899, 12, 31);
            Al = new DateTime(1899, 12, 31);
            Stagionalita = new Stagionalita();
        }

        public int CompareTo(Periodi other)
        {
            return Dal.CompareTo(other.Dal);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Periodi other)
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
            Periodi temp = obj as Periodi;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
