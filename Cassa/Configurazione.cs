using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Configurazione
{
    public class Configurazione
    {
        public string PuntoVendita { get; set; }
        public bool ScontrinoParlante { get; set; }
        public System.Drawing.Font FontGriglia { get; set; }
        public string Operatore { get; set; }
        public DateTime InizioStagione { get; set; }
        public DateTime FineStagione { get; set; }
        public string Listino { get; set; }
        public string StampanteBolletta { get; set; }
        public string ConnectionString { get; set; }
        public string UfficioInsegna { get; set; }
        public bool RichiediPrenotazioneAnnoSuccessivo { get; set; }
        public int NumeroGiorniPerRichiestaAnnoSuccessivo { get; set; }
        public string FinestraRichiestaServizio { get; set; }
        public int StampaBolletta { get; set; }
    }
}
