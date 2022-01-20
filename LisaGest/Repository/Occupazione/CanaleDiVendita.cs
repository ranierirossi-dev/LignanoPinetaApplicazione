using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.Occupazione
{
    [Serializable()]
    public class CanaleDiVendita : IEquatable<CanaleDiVendita>, IComparable<CanaleDiVendita>
    {
        public int ID { get; set; }
        public string Descrizione { get; set; }

        public CanaleDiVendita()
        {
            Descrizione = "";
        }
        public int CompareTo(CanaleDiVendita other)
        {
            return Descrizione.CompareTo(other.Descrizione);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(CanaleDiVendita other)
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
            CanaleDiVendita temp = obj as CanaleDiVendita;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
