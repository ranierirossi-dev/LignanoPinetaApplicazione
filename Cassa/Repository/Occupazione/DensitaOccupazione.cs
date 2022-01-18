using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Occupazione
{
    public class DensitaOccupazione
    {
        public int IDSettore { get; set; }
        public int PaxPreviste { get; set; }

        public decimal MqPax { get; set; }
        public decimal IndiceCovid19 { get; set; }
    }
}
