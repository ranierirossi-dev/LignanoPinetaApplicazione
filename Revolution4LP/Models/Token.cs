using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Revolution4LP.Models
{
    public class TokenRequest
    {
        public string u { get; set; }
        public string p { get; set; }
        public string pId { get; set; }

    }

	public class Token
	{ 
		public string token { get; set; }
	}

    public class TokenResponse
	{
		public int code { get; set; }
		public string message { get; set; }
		public List<Token> data { get; set; }

		public string model { get; set; }
		public int extra { get; set; }
		public int recordsTotal { get; set; }
		public int draw { get; set; }
		public int recordsFiltered { get; set; }
	}
}