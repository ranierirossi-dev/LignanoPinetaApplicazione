using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Repository.Anagrafiche;

namespace Repository.Occupazione
{
    public class Contratto : IEquatable<Contratto>, IComparable<Contratto>
    {
        public int ID { get; set; }
        public int Anno { get; set; }
        public int Progressivo { get; set; }
        public PuntoVendita PuntoVendita { get; set; }
        public Operatore Operatore { get; set; }
        public Nominativo Nominativo { get; set; }
        public Convenzione Convenzione { get; set; }
        public CanaleDiVendita CanaleDiVendita { get; set; }
        public string Annotazioni { get; set; }
        public DateTime DataRegistrazione { get; set; }
        public List<DettaglioContratto> Dettagli { get; set; }
        
        public Contratto()
        {
            PuntoVendita = new PuntoVendita();
            Operatore = new Operatore();
            Nominativo = new Nominativo();
            Convenzione = new Convenzione();
            CanaleDiVendita = new CanaleDiVendita();
            Annotazioni = "";
            DataRegistrazione = DateTime.Now;
            Dettagli = new List<DettaglioContratto>();
        }
        public int CompareTo(Contratto other)
        {
            if (Anno.CompareTo(other.Anno)==0)
            {
                return Progressivo.CompareTo(other.Progressivo);
            }
            return Anno.CompareTo(other.Anno);
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(Contratto other)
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
            Contratto temp = obj as Contratto;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
