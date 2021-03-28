using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Repository.Anagrafiche;

namespace Repository.Mappa
{
    [Serializable()]
    public class PuntoVenditaSettore : IEquatable<PuntoVenditaSettore>, IComparable<PuntoVenditaSettore>
    {
        
        public int ID { get; set; }
        public PuntoVendita PuntoVendita { get; set; }
        public Settore Settore { get; set; }

        public PuntoVenditaSettore()
        {
            PuntoVendita = new PuntoVendita();
            Settore = new Settore();
        }
        public int CompareTo(PuntoVenditaSettore other)
        {
            return ID.CompareTo(other.ID);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(PuntoVenditaSettore other)
        {
            if (ReferenceEquals(null, other))
            {
                return false;
            }
            if (ReferenceEquals(this, other))
            {
                return true;
            }
            return this.ID == other.ID &&
                   Equals(this.PuntoVendita, other.PuntoVendita) &&
                   Equals(this.Settore, other.Settore);
        }

        public override bool Equals(object obj)
        {
            PuntoVenditaSettore temp = obj as PuntoVenditaSettore;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
