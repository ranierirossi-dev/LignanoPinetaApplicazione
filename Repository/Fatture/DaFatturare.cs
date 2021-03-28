using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Fatture
{
    public class DaFatturare
    {
        public string RagioneSociale { get; set; }
        public string Operatore { get; set; }
        public string Convenzione { get; set; }
        
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }
        public DateTime DataRegistrazione { get; set; }
        public int Giorni { get; set; }

        public decimal Tariffa { get; set; }
        public string Settore { get; set; }
        public string Posto { get; set; }

        public bool Fatturare { get; set; }


        public int IdVendita { get; set; }
        public int IdDettaglio { get; set; }
        public int IdNominativo { get; set; }
        public int IdConvenzione { get; set; }
        public string Cognome { get; set; }
        public string Nome { get; set; }
        public string Annotazioni { get; set; }
        public string N_FATTURA { get; set; }
        public DateTime D_FATTURA { get; set; }
        public string CCR { get; set; }

    }
}
