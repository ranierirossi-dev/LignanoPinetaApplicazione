using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Repository.Pacchetti;

namespace Repository.Listini
{
    [Serializable()]
    public class ValoriGrigliaTariffe : IEquatable<ValoriGrigliaTariffe>
    {
        

        public int IDTariffa { get; set; }
        public Listino Listino { get; set; }
        public Pacchetto Pacchetto { get; set; }
        public Posizione Posizione { get; set; }
        public Stagionalita Stagionalita { get; set; }
        public IntervalloGiorni Intervallo { get; set; }
        public decimal Importo { get; set; }
        public decimal Mezza { get; set; }
        public int Divisore { get; set; }
        public override int GetHashCode()
        {
            unchecked
            {
                int result = 17;
                result = result * 23 + ((Listino != null) ? this.Listino.GetHashCode() : 0);
                result = result * 23 + ((Pacchetto != null) ? this.Pacchetto.GetHashCode() : 0);
                result = result * 23 + ((Posizione != null) ? this.Posizione.GetHashCode() : 0);
                result = result * 23 + ((Stagionalita != null) ? this.Stagionalita.GetHashCode() : 0);
                result = result * 23 + ((Intervallo != null) ? this.Intervallo.GetHashCode() : 0);
                result = result * 23 + this.Importo.GetHashCode();
                result = result * 23 + this.Mezza.GetHashCode();
                result = result * 23 + this.Divisore.GetHashCode();
                return result;
            }
        }

        public bool Equals(Tariffa other)
        {
            if (ReferenceEquals(null, other))
            {
                return false;
            }
            if (ReferenceEquals(this, other))
            {
                return true;
            }
            return
                Listino.Equals(other.Listino) && Pacchetto.Equals(other.Pacchetto) && Posizione.Equals(other.Posizione) && Stagionalita.Equals(other.Stagionalita) && Intervallo.Equals(other.IntervalloGiorni);
        }
        public bool Equals(ValoriGrigliaTariffe other)
        {
            if (ReferenceEquals(null, other))
            {
                return false;
            }
            if (ReferenceEquals(this, other))
            {
                return true;
            }
            return Equals(this.Listino, other.Listino) &&
                   Equals(this.Pacchetto, other.Pacchetto) &&
                   Equals(this.Posizione, other.Posizione) &&
                   Equals(this.Stagionalita, other.Stagionalita) &&
                   Equals(this.Intervallo, other.Intervallo) &&
                   this.Importo == other.Importo &&
                   this.Mezza == other.Mezza &&
                   this.Divisore == other.Divisore;
        }

        public override bool Equals(object obj)
        {
            ValoriGrigliaTariffe temp = obj as ValoriGrigliaTariffe;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
