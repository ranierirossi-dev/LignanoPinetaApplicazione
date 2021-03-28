using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.Listini
{
    [Serializable()]
    public class IntervalloGiorni : IEquatable<IntervalloGiorni>, IComparable<IntervalloGiorni>
    {
        public int ID { get; set; }
        public string Descrizione { get; set; }
        public int Da { get; set; }
        public int A { get; set; }
        public bool Stagionale { get; set; }

        public IntervalloGiorni()
        {
            Descrizione = "";
        }
        public int CompareTo(IntervalloGiorni other)
        {
            return (A - Da).CompareTo(other.A - other.Da);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(IntervalloGiorni other)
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
            IntervalloGiorni temp = obj as IntervalloGiorni;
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
