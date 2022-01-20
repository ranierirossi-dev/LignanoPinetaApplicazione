using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Anagrafiche
{
    [Serializable()]
    public class Parametri
    {
        string Nome { get; set; }
        string Valore_Testo { get; set; }
        string Valore_Money { get; set; }
        string Valore_Int { get; set; }
        string Valore_Data { get; set; }
    }
}
