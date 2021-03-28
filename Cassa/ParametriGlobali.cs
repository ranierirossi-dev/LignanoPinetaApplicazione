using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cassa
{
    public static class ParametriGlobali
    {
        public static string FinestraRichiestaServizio;


        public static Color ColoreLibero = Color.LightGreen;
        public static Color ColoreOccupato = Color.LightGray;
        public static Color ColorePagato = Color.LightGreen;
        public static Color ColoreParzialmentePagato = Color.Orange;
        public static Color ColoreNonPagato = Color.OrangeRed;
        public static Color ColorePagatoInternet = Color.Fuchsia;
        public static Color ColoreParzialmentePagatoInternet = Color.Fuchsia;
        public static Color ColoreProvvisoria = Color.Yellow;

        public static string PathPdfs = Application.StartupPath;
        public static string PathTemplates = Application.StartupPath;
    }

}
