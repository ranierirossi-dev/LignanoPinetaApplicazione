using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.Listini
{
    [Serializable()]
    public class Stagionalita: IEquatable<Stagionalita>, IComparable<Stagionalita>
    {
        public int ID { get; set; }
        public string Descrizione { get; set; }
        public int Priorita { get; set; }
        public bool Stagionale { get; set; }
        public int Anno { get; set; }
        public List<Periodi> Periodi { get; set; }

        public bool ContainsDate(DateTime data)
        {
            foreach (Periodi periodo in Periodi)
            {
                if (data >= periodo.Dal && data <= periodo.Al)
                    return true;
            }
            return false;
        }

        public Stagionalita()
        {
            Descrizione = "";
            Periodi = new List<Periodi>();
            Anno = DateTime.Today.Year;
        }
        public int CompareTo(Stagionalita other)
        {
            return Priorita.CompareTo(other.Priorita);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Stagionalita other)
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
            Stagionalita temp = obj as Stagionalita;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
        public override string ToString()
        {
            return Descrizione;
        }
    }
}
