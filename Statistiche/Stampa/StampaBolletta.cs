using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Repository.Occupazione;

namespace Statistiche.Stampa
{
    public static class StampaBolletta
    {
        public static string TraduciUfficio(string originale)
        {
            switch (originale)
            {
                case "B 01":
                case "UFF01":
                    return "Ufficio 1";
                case "B 01BIS":
                case "UFF01BIS":
                    return "Ufficio 1 Bis";
                case "B 01TER":
                case "UFF01TER":
                    return "Ufficio 1 Ter";
                case "B 04":
                case "UFF04":
                    return "Ufficio 4";
                case "B 05":
                case "UFF05":
                    return "Ufficio 5";
                case "B 06":
                case "UFF06":
                    return "Ufficio 6";
                case "B 07":
                case "UFF07":
                    return "Ufficio 7";
                case "B 10":
                case "UFF10":
                    return "Ufficio 10";
                case "B 11":
                case "UFF11":
                    return "Ufficio 11";
                case "B 17":
                case "UFF17":
                    return "Ufficio 17";
                case "B 18":
                case "UFF18":
                    return "Ufficio 18";
                default:
                    return originale;
            }

        }


    }
}
