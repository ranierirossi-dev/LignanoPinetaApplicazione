using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Repository.Pacchetti;

namespace Repository.Listini
{
    [Serializable()]
    public class Tariffa : IEquatable<Tariffa>, IComparable<Tariffa>
    {
        public int ID { get; set; }
        public Listino Listino { get; set; }
        public Pacchetto Pacchetto { get; set; }
        public Stagionalita Stagionalita { get; set; }
        public IntervalloGiorni IntervalloGiorni { get; set; }
        public Posizione Posizione { get; set; }
        public decimal Importo { get; set; }
        public decimal ImportoMezza { get; set; }
        public int Divisore { get; set; }
        
        public Tariffa()
        {
            Listino = new Listino();
            Pacchetto = new Pacchetto();
            Stagionalita = new Stagionalita();
            IntervalloGiorni = new IntervalloGiorni();
            Posizione = new Posizione();
        }

        public bool EqualsLogico(Tariffa other)
        {
            return Listino.Equals(other.Listino) && Pacchetto.Equals(other.Pacchetto) && Posizione.Equals(other.Posizione) && Stagionalita.Equals(other.Stagionalita) && IntervalloGiorni.Equals(other.IntervalloGiorni);
        }

        
        public int CompareTo(Tariffa other)
        {
            return Importo.CompareTo(other.Importo);
        }

        public override int GetHashCode()
        {
            return ID;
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
            return this.ID == other.ID;
        }

        public override bool Equals(object obj)
        {
            Tariffa temp = obj as Tariffa;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
