using System.Collections.Generic;

namespace InserimentoPrezzi.Models
{
    public class SalvaPrezziRequest
    {
        public string Code { get; set; }
        public string Sub { get; set; }
        public List<RigaPrezzo> Righe { get; set; }

        public SalvaPrezziRequest()
        {
            Righe = new List<RigaPrezzo>();
        }
    }

    public class RigaPrezzo
    {
        public string Data { get; set; }
        public decimal? Intera { get; set; }
        public decimal? Mezza { get; set; }
    }
}
