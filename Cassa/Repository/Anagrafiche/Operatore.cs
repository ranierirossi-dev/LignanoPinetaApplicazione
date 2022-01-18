using System;
using System.Collections.Generic;
using System.Drawing;

namespace Repository.Anagrafiche
{
    [Serializable()]
    public class Operatore : IEquatable<Operatore>, IComparable<Operatore>
    {
        public int ID { get; set; }
        public string Nominativo { get; set; }
        public string Password { get; set; }

        public bool OperatoreEsterno { get; set; }
        public Color Colore { get; set; }


        public bool CanMakeDiscounts { get; set; }
        public bool CanChangePrice { get; set; }
        public bool CanReverseAmount { get; set; }

        public bool ModifyAllotment { get; set; }

        public List<PuntoVendita> PuntiVendita { get; set; }

        public Operatore()
        {
            Nominativo = Password = "";
            PuntiVendita = new List<PuntoVendita>();
        }

        public int CompareTo(Operatore other)
        {
            return Nominativo.CompareTo(other.Nominativo);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Operatore other)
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
            Operatore temp = obj as Operatore;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
        public override string ToString()
        {
            return this.Nominativo;
        }
    }
}
