using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ManagerArchivi
{
    public class VoceChiusura
    {
        public string PuntoVendita { get; set; }
        public int IDVendita { get; set; }
        public DateTime Data { get; set; }
        public DateTime Registrazione { get; set; }
        public decimal Importo { get; set; }
        public string TipoOperazione { get; set; }
        public string TipoVoceIncasso { get; set; }
        public string Operatore { get; set; }
        public int Colonna { get; set; }

        public string Zona { get; set; }

    }
}
