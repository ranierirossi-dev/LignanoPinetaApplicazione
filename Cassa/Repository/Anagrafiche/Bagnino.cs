using System;
using System.Collections.Generic;

namespace Repository.Anagrafiche
{
    [Serializable()]
    public class Bagnino : IEquatable<Bagnino>, IComparable<Bagnino>
    {
        public int ID { get; set; }
        public string Nominativo { get; set; }
        public string Password { get; set; }

        public Bagnino()
        {
            Nominativo = Password = "";
        }

        public int CompareTo(Bagnino other)
        {
            return Nominativo.CompareTo(other.Nominativo);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Bagnino other)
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
            Bagnino temp = obj as Bagnino;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }

        public override string ToString()
        {
            return this.Nominativo;
        }
    }
}
