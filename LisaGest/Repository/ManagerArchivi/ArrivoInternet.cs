using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ManagerArchivi
{
    public class ArrivoInternet
    {
        public string Insegna { get; set; }
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }
        public string Ufficio { get; set; }
        public string Pacchetto { get; set; }
        public int Fila { get; set; }
        public int Impianto { get; set; }
        public string Posto { get; set; }
    }
}
