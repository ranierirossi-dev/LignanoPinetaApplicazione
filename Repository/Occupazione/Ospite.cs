using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Occupazione
{
    public class Ospite
    {
        public int ID { get; set; }
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }
        public string Descrizione { get; set; }
        public int IDSettore { get; set; }
        public int Riga { get; set; }
        public int Colonna { get; set; }

        public override int GetHashCode()
        {
            return this.ID;
        }
        public bool Equals(Ospite other)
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
            Ospite temp = obj as Ospite;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
