using System;
using System.IO;
using System.Text;

namespace Cassa.Servizi
{
    public static class LogSergio
    {
        private static readonly object _lock = new object();

        public static string GetLogPath()
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DRBeach",
                "sergio");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "sergio_" + DateTime.Now.ToString("yyyyMMdd") + ".log");
        }

        public static void Scrivi(string riga)
        {
            try
            {
                string testo = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] "
                             + (riga ?? "") + Environment.NewLine;
                lock (_lock)
                {
                    File.AppendAllText(GetLogPath(), testo, Encoding.UTF8);
                }
            }
            catch
            {
            }
        }
    }
}
