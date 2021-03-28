using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Anagrafiche
{
    [Serializable()]
    public class Parametro
    {
        public string Nome { get; set; }
        public string Valore_Testo { get; set; }
        public string Valore_Money { get; set; }
        public string Valore_Int { get; set; }
        public string Valore_Data { get; set; }
    }
}
