using System;
using System.Linq;


namespace Repository.Incassi
{
    [Serializable()]
    public class TipoIncasso: IEquatable<TipoIncasso>, IComparable<TipoIncasso>
    {
        public int ID { get; set; }
        public string Descrizione { get; set; }

        public TipoIncasso()
        {
            Descrizione = "";
        }
        public int CompareTo(TipoIncasso other)
        {
            return Descrizione.CompareTo(other.Descrizione);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(TipoIncasso other)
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
            TipoIncasso temp = obj as TipoIncasso;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
