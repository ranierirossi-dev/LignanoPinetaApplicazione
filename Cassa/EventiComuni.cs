using Repository.Incassi;
using Repository.Occupazione;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cassa.Eventi
{
    public class DettaglioEventArgs : EventArgs
    {
        public DettaglioVendita Dettaglio { get; set; }
        public DettaglioEventArgs()
        {
            Dettaglio = new DettaglioVendita();
        }
    }
    public class VenditaEventArgs : EventArgs
    {
        public Vendita Vendita { get; set; }
        public bool ByPassControlloEsistenza { get; set; }
        public VenditaEventArgs()
        {
            Vendita = new Vendita();

        }
    }
    public class PackEventArgs : EventArgs
    {
        public Pack PackOriginal { get; set; }
        public Pack PackToSell { get; set; }
        public PackEventArgs()
        {
            PackToSell = new Pack();
            PackOriginal = new Pack();
        }
    }

}
