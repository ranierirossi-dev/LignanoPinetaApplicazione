using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Repository.Occupazione;

namespace DrBeachAdmin.Stampa
{
    [StructLayout(LayoutKind.Sequential)]
    public struct DOCINFO
    {
        [MarshalAs(UnmanagedType.LPWStr)]
        public string pDocName;
        [MarshalAs(UnmanagedType.LPWStr)]
        public string pOutputFile;
        [MarshalAs(UnmanagedType.LPWStr)]
        public string pDataType;
    }

    public class PrintDirect
    {
        [DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = false,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long OpenPrinter(string pPrinterName, ref IntPtr phPrinter, int pDefault);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = false,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long StartDocPrinter(IntPtr hPrinter, int Level, ref DOCINFO pDocInfo);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = true,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Ansi, ExactSpelling = true,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long WritePrinter(IntPtr hPrinter, string data, int buf, ref int pcWritten);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = true,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = true,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = true,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long ClosePrinter(IntPtr hPrinter);
    }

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

        public static void StampaSuStampante(Bolletta b)
        {
            System.IntPtr lhPrinter = new System.IntPtr();

            DOCINFO di = new DOCINFO();
            int pcWritten = 0;

            di.pDocName = "Bolletta";
            di.pDataType = "RAW";

            //lhPrinter contains the handle for the printer opened
            //If lhPrinter is 0 then an error has occured
            PrintDirect.OpenPrinter(b.Stampante, ref lhPrinter, 0);
            PrintDirect.StartDocPrinter(lhPrinter, 1, ref di);
            PrintDirect.StartPagePrinter(lhPrinter);

            
            string resetTipo = Char.ConvertFromUtf32(27) + Char.ConvertFromUtf32(64);
            PrintDirect.WritePrinter(lhPrinter, resetTipo, resetTipo.Length, ref pcWritten);

            RigaStampa.TipoRiga lastTipo = RigaStampa.TipoRiga.Corpo;

            try
            {
                foreach (var riga in b.Righe)
                {
                    string tipo="";
                    switch (riga.Tipo)
                    {
                        case RigaStampa.TipoRiga.H1:
                            if (riga.Tipo != lastTipo)
                            {
                                tipo = Char.ConvertFromUtf32(27) + Char.ConvertFromUtf32(33) + Char.ConvertFromUtf32(48);
                                PrintDirect.WritePrinter(lhPrinter, tipo, tipo.Length, ref pcWritten);
                                lastTipo = riga.Tipo;
                            }
                            break;
                        case RigaStampa.TipoRiga.H2:
                            if (riga.Tipo != lastTipo)
                            {
                                tipo = Char.ConvertFromUtf32(29) + Char.ConvertFromUtf32(33) + Char.ConvertFromUtf32(16);
                                PrintDirect.WritePrinter(lhPrinter, tipo, tipo.Length, ref pcWritten);
                                lastTipo = riga.Tipo;
                            }
                            break;
                        case RigaStampa.TipoRiga.H3:
                            
                            break;
                        case RigaStampa.TipoRiga.H4:
                            
                            break;
                        case RigaStampa.TipoRiga.H5:
                            
                            break;
                        case RigaStampa.TipoRiga.Corpo:
                            if (riga.Tipo != lastTipo)
                            {
                                tipo = resetTipo;
                                PrintDirect.WritePrinter(lhPrinter, tipo, tipo.Length, ref pcWritten);
                                lastTipo = riga.Tipo;
                            }
                            break;
                        default:
                            
                            break;
                    }
                    PrintDirect.WritePrinter(lhPrinter, riga.Testo, riga.Testo.Length, ref pcWritten);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            
            PrintDirect.WritePrinter(lhPrinter, Char.ConvertFromUtf32(27) + "m", 2, ref pcWritten);
            
            PrintDirect.EndPagePrinter(lhPrinter);
            PrintDirect.EndDocPrinter(lhPrinter);
            PrintDirect.ClosePrinter(lhPrinter);

        }
    }
}
