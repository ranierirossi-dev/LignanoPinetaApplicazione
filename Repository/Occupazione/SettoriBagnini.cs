using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Occupazione
{
    public class SettoriBagnini
    {
        public int IDSettore { get; set; }
        public int ID { get; set; }
        public string Nominativo { get; set; }

        public override string ToString()
        {
            return this.Nominativo;
        }

    }
}
