using System;
using System.Drawing;
using System.Linq;
using System.ComponentModel;

namespace Repository.Anagrafiche
{
    [Serializable()]
    public class Convenzione : IEquatable<Convenzione>, IComparable<Convenzione>
    {
        
        public int ID { get; set; }
        
        public string Insegna { get; set; }
        public Color Colore { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string RagSoc1 { get; set; }
        public string RagSoc2 { get; set; }
        public string Indirizzo { get; set; }
        public string Cap { get; set; }
        public string Localita { get; set; }
        public string Provincia { get; set; }
        public string Stato { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Cellulare { get; set; }
        public string Telefono { get; set; }
        public string Fax { get; set; }
        public string Email1 { get; set; }
        public string Email2 { get; set; }
        public string LocalitaCompleta
        {
            get
            {
                return string.Format("{0} {1} {2} {3}", Cap, Localita, Provincia, Stato).Trim();
            }
        }

        public Convenzione()
        {
            Insegna = "";
            Colore = Color.White;
            UserName = Password = "";
            RagSoc1 = RagSoc2 = "";
            Indirizzo = "";
            Cap = Localita = Provincia = Stato = "";
            CodiceFiscale = PartitaIva = "";
            Cellulare = Telefono = Fax = Email1 = Email2="";
        }
        public int CompareTo(Convenzione other)
        {
            return (RagSoc1 + RagSoc2).CompareTo(other.RagSoc1 +other.RagSoc2);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Convenzione other)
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
            Convenzione temp = obj as Convenzione;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }

        public override string ToString()
        {

            if ((this.RagSoc1 + " " + this.RagSoc2).Trim()!="") return (this.RagSoc1 + " " + this.RagSoc2).Trim();
            if ((this.Insegna).Trim() != "") return (this.Insegna).Trim();
            return this.ID.ToString();
        }

    }
}
