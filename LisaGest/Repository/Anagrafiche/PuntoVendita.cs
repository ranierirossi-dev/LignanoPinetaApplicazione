using System;
using System.Collections.Generic;
using System.Linq;
using Repository.Mappa;

namespace Repository.Anagrafiche
{
    [Serializable()]
    public class PuntoVendita : IEquatable<PuntoVendita>, IComparable<PuntoVendita>
    {
        public int ID { get; set; }
        public string Insegna { get; set; }
        public string IpKube { get; set; }
        public int PortaKube { get; set; }
        public DateTime OrarioMezzaGiornata { get; set; }
        public string Indirizzo { get; set; }
        public string Cap { get; set; }
        public string Localita { get; set; }
        public string Provincia { get; set; }
        public string Stato { get; set; }
        public string Telefono { get; set; }
        public List<Operatore> Operatori { get; set; }
        public List<Settore> Settori { get; set; }

        public string LocalitaCompleta 
        { 
            get 
            {
                return string.Format("{0} {1} {2} {3}",Cap, Localita, Provincia, Stato).Trim();
            } 
        }

        public PuntoVendita()
        {
            Insegna = IpKube = "";
            Indirizzo = Cap = Localita = Provincia = Stato = "";
            Telefono = "";
            OrarioMezzaGiornata = new DateTime(1899, 12, 31, 14, 00, 00);
            Operatori = new List<Operatore>();
            Settori = new List<Settore>();
        }
        public int CompareTo(PuntoVendita other)
        {
            return Insegna.CompareTo(other.Insegna);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(PuntoVendita other)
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
            PuntoVendita temp = obj as PuntoVendita;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }

        public override string ToString()
        {
            return this.Insegna;
        }

    }
}
