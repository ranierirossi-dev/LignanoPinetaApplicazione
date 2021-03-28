using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.Pacchetti
{
    [Serializable()]
    public class Iva
    {
        public int ID { get; set; }
        public string Sigla { get; set; }
        public string Descrizione { get; set; }
        public int Aliquota { get; set; }

        public Iva()
        {
            Sigla = "";
            Descrizione = "";
        }
        public override string ToString()
        {
            return string.Format("ID: {0}, Sigla: {1}, Descrizione: {2}, Aliquota: {3}", ID, Sigla, Descrizione, Aliquota);
        }

        public int CompareTo(Iva other)
        {
            return ID.CompareTo(other.ID);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Iva other)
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
            Iva temp = obj as Iva;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
