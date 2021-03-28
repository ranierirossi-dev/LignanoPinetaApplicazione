using System;
using System.Linq;

namespace Repository.Anagrafiche
{
    [Serializable()]
    public class Nominativo : IEquatable<Nominativo>, IComparable<Nominativo>
    {
        public int ID { get; set; }
        public string Titolo { get; set; }
        public string Cognome { get; set; }
        public string Nome { get; set; }
        public string Indirizzo { get; set; }
        public string Cap { get; set; }
        public string Localita { get; set; }
        public string Provincia { get; set; }
        public string Stato { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email1 { get; set; }
        public string Email2 { get; set; }
        public string Telefono { get; set; }
        public string Cellulare { get; set; }
        public string Fax { get; set; }
        public DateTime DataNascita { get; set; }
        public string LocalitaNascita { get; set; }

        public bool Disabile { get; set; }
        public bool ForzeOrdine { get; set; }
        public bool Dipendente { get; set; }
        public string RiferimentoDisabilita { get; set; }
        public string RiferimentoForzeOrdine { get; set; }


        public DateTime DataRegistrazione { get; set; }
        public bool Privacy { get; set; }
        public DateTime DataAccettazione { get; set; }
        public string LocalitaCompleta
        {
            get
            {
                return string.Format("{0} {1} {2} {3}", Cap, Localita, Provincia, Stato).Trim();
            }
        }
        public string NominativoCompleto
        {
            get
            {
                return string.Format("{0} {1}", Cognome, Nome).Trim();
            }
        }

        public Nominativo()
        {
            Titolo = "";
            Cognome = Nome= "";
            Indirizzo = Cap = Localita = Provincia = Stato = "";
            CodiceFiscale = PartitaIva = "";
            Email1 = Email2 = Telefono = Cellulare = Fax = "";
            DataNascita = new DateTime(1899, 12, 31);
            LocalitaNascita = "";
            DataRegistrazione = DateTime.Now;
            Privacy = true;
            DataAccettazione = DateTime.Today;
            RiferimentoDisabilita = RiferimentoForzeOrdine = "";
        }

        public int CompareTo(Nominativo other)
        {
            return (Cognome + Nome).CompareTo(other.Cognome + other.Nome);
        }

        public override int GetHashCode()
        {
                return ID;
        }

        public bool Equals(Nominativo other)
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
            Nominativo temp = obj as Nominativo;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }

        public override string ToString()
        {
            return this.NominativoCompleto;
        }   
    }
}
