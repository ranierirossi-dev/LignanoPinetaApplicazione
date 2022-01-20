using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.Occupazione
{
    [Serializable()]
    public class TipoVoceDettaglioContratto : IEquatable<TipoVoceDettaglioContratto>, IComparable<TipoVoceDettaglioContratto>
    {
        
        public int ID { get; set; }
        public string Descrizione { get; set; }
        public bool OccupaPosto { get; set; }

        public TipoVoceDettaglioContratto()
        {
            Descrizione = "";
        }
        public int CompareTo(TipoVoceDettaglioContratto other)
        {
            return Descrizione.CompareTo(other.Descrizione);
        }

        public override int GetHashCode()
        {
                return ID;
        }

        public bool Equals(TipoVoceDettaglioContratto other)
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
            TipoVoceDettaglioContratto temp = obj as TipoVoceDettaglioContratto;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
