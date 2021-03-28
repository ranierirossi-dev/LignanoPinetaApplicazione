using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DrBeachAdmin.Stampa
{
    public class Bolletta
    {
        public string Stampante { get; set; }
        public List<RigaStampa> Righe { get; set; }
    }
}
