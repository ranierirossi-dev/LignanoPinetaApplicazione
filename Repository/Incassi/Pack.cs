using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Incassi
{
    public class Pack
    {
        public int ID { get; set; }
        public string Codice { get; set; }
        public decimal Costo { get; set; }
        public int Ingressi { get; set; }
        public int Usati { get; set; }
        public bool Venduto { get; set; }
        public DateTime DataVendita { get; set; }

        public int CompareTo(Voucher other)
        {
            return Codice.CompareTo(other.Codice);
        }

        public override int GetHashCode()
        {
            return this.GetHashCode();
        }

        public bool Equals(Voucher other)
        {
            if (ReferenceEquals(null, other))
            {
                return false;
            }
            if (ReferenceEquals(this, other))
            {
                return true;
            }
            return this.Codice == other.Codice;
        }

        public override bool Equals(object obj)
        {
            Voucher temp = obj as Voucher;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
        public Voucher Clone()
        {
            Type type = this.GetType();
            Voucher r = new Voucher();
            var props = type.GetProperties();
            foreach (var prop in props)
            {
                var a = prop.GetValue(this);
                if (prop.CanWrite)
                    prop.SetValue(r, a);
            }
            return r;
        }
    }
}
