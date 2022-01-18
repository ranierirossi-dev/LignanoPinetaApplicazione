using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.Listini
{
    public class LunghezzaPeriodo : IEquatable<LunghezzaPeriodo>, IComparable<LunghezzaPeriodo>
    {
        public int ID { get; set; }
        public string Descrizione { get; set; }
        public int Da { get; set; }
        public int A { get; set; }

        public LunghezzaPeriodo()
        {
            Descrizione = "";
        }
        public int CompareTo(LunghezzaPeriodo other)
        {
            return (A - Da).CompareTo(other.A - other.Da);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(LunghezzaPeriodo other)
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
            LunghezzaPeriodo temp = obj as LunghezzaPeriodo;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
