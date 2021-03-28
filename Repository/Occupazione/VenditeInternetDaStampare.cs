using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Occupazione
{
    public class VenditeInternetDaStampare
    {
        public int IDZona { get; set; }
        public int IDSettore { get; set; }
        public int IDVendita { get; set; }
        public string Annotazioni { get; set; }
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }
        public decimal Totale_incassato { get; set; }
        public string Zona { get; set; }
        public string Settore { get; set; }
        public int Riga { get; set; }
        public int Colonna { get; set; }
        public string Posto { get; set; }
        public string Posto2 { get; set; }

    }
}
