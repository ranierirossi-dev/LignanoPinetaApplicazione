using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.Anagrafiche
{
    [Serializable()]
    public class OperatorePuntoVendita
    {
        public int ID { get; set; }
        public PuntoVendita PuntoVendita { get; set; }
        public Operatore Operatore { get; set; }

        public OperatorePuntoVendita()
        {
            PuntoVendita = new PuntoVendita();
            Operatore = new Operatore();
        }
        public int CompareTo(OperatorePuntoVendita other)
        {
            return ID.CompareTo(other.ID);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(OperatorePuntoVendita other)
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
                   Equals(this.Operatore, other.Operatore);
        }

        public override bool Equals(object obj)
        {
            OperatorePuntoVendita temp = obj as OperatorePuntoVendita;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
