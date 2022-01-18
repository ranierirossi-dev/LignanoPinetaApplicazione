using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Occupazione
{
    [Serializable()]
    public class VenditaControlloContabile
    {
        
        public int Id { get; set; }
        public string PuntoVendita { get; set; }
        public string Settore { get; set; }
        public DateTime Dal { get; set; }
        public string DalTesto
        {
            get
            {
                try
                {
                    return Dal.ToString("dd/MM/yy");
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }
        public DateTime Al { get; set; }
        public string AlTesto
        {
            get
            {
                try
                {
                    return Al.ToString("dd/MM/yy");
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }
        public int IDSettore { get; set; }
        public DateTime? DataScadenzaPreventivo { get; set; }
        public DateTime? DataScadenzaCopertura { get; set; }
        
        public decimal Lordo { get; set; }
        public decimal Sconto { get; set; }
        public decimal Netto { get; set; }
        public decimal Incassato { get; set; }
        public decimal Saldo { get; set; }
        public decimal Prodotti { get; set; }
        public decimal Accessori { get; set; }
        public decimal Extra { get; set; }
        
        
        public string Convenzione { get; set; }
        public string Cognome { get; set; }
        public string Nome { get; set; }
        public string Email1 { get; set; }
        public string Email2 { get; set; }
        public string Cellulare { get; set; }
        public string Telefono { get; set; }

        public bool Chiusa { get; set; }
        public bool Stornata { get; set; }

        public string Operatore { get; set; }

        public bool Marker { get; set; }
    }
}
