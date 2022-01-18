using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Repository.Listini;
using Repository.Mappa;
using Repository.Pacchetti;

namespace Repository.Occupazione
{
    public class DettaglioVenditaRecord : IComparable
    {
        public int ID { get; set; }
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }
        public int IDSettore { get; set; }
        public string InsegnaPosto { get; set; }
        public string InsegnaPosto2 { get; set; }
        public bool Annullato {get;set;}
        public DateTime DataServer { get; set; }

        public DettaglioVenditaRecord()
        {

        }

        public int CompareTo(object obj)
        {
            if (this.Dal > ((DettaglioVenditaRecord)obj).Dal) return 1;
            if (this.Dal == ((DettaglioVenditaRecord)obj).Dal) return 0;
            if (this.Dal < ((DettaglioVenditaRecord)obj).Dal) return -1;
            return 0;
        }

        public DettaglioVenditaRecord Clone()
        {
            Type type = this.GetType();
            DettaglioVenditaRecord r = new DettaglioVenditaRecord();
            var props = type.GetProperties();
            foreach (var prop in props)
            {
                var a = prop.GetValue(this);
                if (prop.CanWrite)
                    prop.SetValue(r, a);
            }
            return r;
        }
    }
}
