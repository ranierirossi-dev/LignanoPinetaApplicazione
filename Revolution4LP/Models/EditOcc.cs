using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;

namespace Revolution4LP.Models
{
    public class datoConData
    {
        public DateTime data { get; set; }
        /// <summary>
        /// Canale proveniente dal PMS
        /// </summary>
        public string c { get; set; }
        /// <summary>
        /// Tipologia Camera
        /// </summary>
        public string t { get; set; }
        /// <summary>
        /// Dato occupazionale
        /// </summary>
        public int o { get; set; }
        /// <summary>
        /// Retta
        /// </summary>
        public double r { get; set; }
        /// <summary>
        /// Gruppi(0 = NO / 1 = SI)
        /// </summary>
        public int g { get; set; }

    }

    public class dato
    {
        /// <summary>
        /// Canale proveniente dal PMS
        /// </summary>
        public string c { get; set; }
        /// <summary>
        /// Tipologia Camera
        /// </summary>
        public string t { get; set; }
        /// <summary>
        /// Dato occupazionale
        /// </summary>
        public int o { get; set; }
        /// <summary>
        /// Retta
        /// </summary>
        public double r { get; set; }
        /// <summary>
        /// Gruppi(0 = NO / 1 = SI)
        /// </summary>
        public int g { get; set; }

    }
    public class dayrecord
    {
        /// <summary>
        /// giorno nel formato ddMMyyyy
        /// </summary>
        public string day { get; set; }
        public List<dato> data { get; set; }
    }

    public class EditOcc
    {
        public string token { get; set; }
        public List<dayrecord> days { get; set; }


    }

    public class EditOccResponse
    {
        public int code { get; set; }
        public string message { get; set; }
        public List<string> data { get; set; }
        public List<string> model { get; set; }
        public int extra { get; set; }
        public int MyProperty { get; set; }
    }
}