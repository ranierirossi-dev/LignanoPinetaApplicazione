using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrBeachAdmin.Stampa
{
    public class RigaStampa
    {
        public enum TipoRiga
        { 
            H1,
            H2,
            H3,
            H4,
            H5,
            Corpo
        }

        public TipoRiga Tipo { get; set; }
        public string Testo { get; set; }

        public override string ToString()
        {
            return Testo;
        }
    }
}
