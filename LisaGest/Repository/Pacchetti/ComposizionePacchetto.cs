using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.Pacchetti
{
    [Serializable()]
    public class ComposizionePacchetto : IEquatable<ComposizionePacchetto>, IComparable<ComposizionePacchetto>
    {
        public int ID { get; set; }
        public Materiale Materiale { get; set; }
        public Pacchetto Pacchetto { get; set; }
        public int Qta { get; set; }
        public ComposizionePacchetto()
        {
            Materiale = new Materiale();
            Pacchetto = new Pacchetto();
        }
        public int CompareTo(ComposizionePacchetto other)
        {
            return Materiale.CompareTo(other.Materiale);
        }

        public override int GetHashCode()
        {
            return Qta;
        }

        public bool Equals(ComposizionePacchetto other)
        {
            if (ReferenceEquals(null, other))
            {
                return false;
            }
            if (ReferenceEquals(this, other))
            {
                return true;
            }
            return Equals(this.Materiale, other.Materiale) && Equals(this.Pacchetto, other.Pacchetto);
        }

        public override bool Equals(object obj)
        {
            ComposizionePacchetto temp = obj as ComposizionePacchetto;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
