using System;
using System.Linq;
using Repository.Anagrafiche;

namespace Repository.Incassi
{
    public class VociIncasso : IEquatable<VociIncasso>, IComparable<VociIncasso>
    {
        public int ID { get; set; }
        public DateTime Data { get; set; }
        public int IDPrenotazione { get; set; }
        public int IDTipoVoce { get; set; }
        public int IDBuono { get; set; }
        public int Importo { get; set; }
        public DateTime DataRegistrazione { get; set; }
        public Operatore Operatore { get; set; }

        public VociIncasso()
        {
            Data = DateTime.Today;
            DataRegistrazione = DateTime.Now;
            Operatore = new Operatore();
        }
        public int CompareTo(VociIncasso other)
        {
            return Data.CompareTo(other.Data);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(VociIncasso other)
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
            VociIncasso temp = obj as VociIncasso;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
