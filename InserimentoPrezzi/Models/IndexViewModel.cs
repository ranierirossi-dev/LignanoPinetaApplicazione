using System.Collections.Generic;

namespace InserimentoPrezzi.Models
{
    public class IndexViewModel
    {
        public List<Pacchetto> Pacchetti { get; set; }
        public string CodeSelezionato { get; set; }
        public string SubSelezionato { get; set; }
        public List<string> SubDisponibili { get; set; }
        public List<GiornataPrezzo> Giornate { get; set; }

        public IndexViewModel()
        {
            Pacchetti = new List<Pacchetto>();
            SubDisponibili = new List<string>();
            Giornate = new List<GiornataPrezzo>();
        }
    }
}
