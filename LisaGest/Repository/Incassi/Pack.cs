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

        public int CompareTo(Pack other)
        {
            return Codice.CompareTo(other.Codice);
        }

        public override int GetHashCode()
        {
            return this.GetHashCode();
        }

        public bool Equals(Pack other)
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
            Pack temp = obj as Pack;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
        public Pack Clone()
        {
            Type type = this.GetType();
            Pack r = new Pack();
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
