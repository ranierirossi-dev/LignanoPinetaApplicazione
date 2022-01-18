using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Mappa;

namespace Repository.Anagrafiche
{
    [Serializable()]
    public class AbbinamentoPostoConvenzione : IEquatable<AbbinamentoPostoConvenzione>
    {
        public int ID { get; set; }
        public Convenzione Convenzione { get; set; }
        public Posto Posto { get; set; }
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }

        public AbbinamentoPostoConvenzione()
        {
            Convenzione = new Convenzione();
            Posto = new Posto();
            Dal = new DateTime(1899, 12, 31);
            Al = new DateTime(1899, 12, 31);
        }
        public override int GetHashCode()
        {
            return ID;
        }

        public bool Equals(AbbinamentoPostoConvenzione other)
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
            AbbinamentoPostoConvenzione temp = obj as AbbinamentoPostoConvenzione;
            if (temp == null)
                return false;
            return this.Equals(temp);
        }
    }
}
