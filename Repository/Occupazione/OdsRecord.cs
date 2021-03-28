using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Occupazione
{
    [Serializable()]
    public class OdsRecord
    {
        public int Id { get; set; }
        public int IdVendita { get; set; }
        public int IDPacchetto { get; set; }
        public int IDSettore { get; set; }
        public int IDPosizione { get; set; }




        public string Settore { get; set; }
        public string Operatore { get; set; }
        public string Posizione { get; set; }


        public DateTime Dal { get; set; }
        public string DalTesto 
        {
            get
            {
                try
                {
                    return Dal.ToString("dd/MM/yyyy");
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
                    return Dal.ToString("dd/MM/yyyy");
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }

        public string Pacchetto { get; set; }
        public string Posto2 { get; set; }
        public string Accessori { get; set; }


        public string Bagnino { get; set; }


        public string Posto { get; set; }
        public string Convenzione { get; set; }

        public int Riga { get; set; }
        public int Colonna { get; set; }
        public decimal Importo { get; set; }
        public int PercSconto { get; set; }
        public decimal ImportoSconto { get; set; }
        public int IDPadre { get; set; }
        public int IDOperatore { get; set; }
        public bool Prodotto { get; set; }
        public bool Accessorio { get; set; }
        public bool Extra { get; set; }

        public bool Marker { get; set; }
    }
}
