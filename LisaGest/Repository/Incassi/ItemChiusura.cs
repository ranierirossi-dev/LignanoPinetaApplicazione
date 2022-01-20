using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Incassi
{
    public class ItemChiusura
    {
        public string PuntoVendita { get; set; }
        public string Operatore { get; set; }
        public DateTime DataOra { get; set; }
        public decimal Caparra { get; set; }
        public decimal Corrispettivo { get; set; }
        public string Tipo { get; set; }
        public string Modalita { get; set; }
        public int IDVendita { get; set; }
        public int Anno { get; set; }
        public decimal RimaneDaPagare { get; set; }

    }
    public class GroupChiusura
    {
        public int Anno { get; set; }
        public string PuntoVendita { get; set; }
        public string Operatore { get; set; }
        public DateTime Data { get; set; }
        public string Descrizione { get; set; }
        public string Qta { get; set; }
        public decimal Caparra { get; set; }
        public decimal Corrispettivo { get; set; }
    }
}
