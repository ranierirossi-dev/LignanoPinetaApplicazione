using System;

namespace InserimentoPrezzi.Models
{
    public class GiornataPrezzo
    {
        public DateTime Data { get; set; }
        public decimal? Intera { get; set; }
        public decimal? Mezza { get; set; }
    }
}
