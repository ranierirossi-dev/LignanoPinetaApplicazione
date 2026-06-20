using System;

namespace InserimentoPrezzi.Models
{
    [Serializable]
    public class Pacchetto
    {
        public int ID { get; set; }
        public string Sigla { get; set; }
        public string Descrizione { get; set; }

        public string Display
        {
            get { return string.IsNullOrEmpty(Descrizione) ? Sigla : Sigla + " - " + Descrizione; }
        }
    }
}
