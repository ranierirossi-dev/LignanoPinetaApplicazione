using System;

using System.Linq;


namespace Repository.Incassi
{
    [Serializable()]
    public class ModalitaIncasso : IEquatable<ModalitaIncasso>, IComparable<ModalitaIncasso>
    {
        public int ID { get; set; }
        public string Descrizione { get; set; }

        public ModalitaIncasso()
        {
            Descrizione = "";
        }
        public int CompareTo(ModalitaIncasso other)
        {
            return Descrizione.CompareTo(other.Descrizione);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(ModalitaIncasso other)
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
            ModalitaIncasso temp = obj as ModalitaIncasso;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
