using Repository.Anagrafiche;
using System;

namespace Repository.Occupazione
{
    [Serializable()]
    public class DettaglioVenditaConBagnino: DettaglioVendita
    {
        public int IDConvenzione { get; set; }
        public Bagnino Bagnino { get; set; }
    }
}
