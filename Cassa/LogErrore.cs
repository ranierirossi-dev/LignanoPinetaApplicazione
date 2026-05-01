using System;
using System.IO;
using System.Text;

namespace Cassa
{
    public static class LogErrore
    {
        private static readonly object _lock = new object();
        private static string _logPath;

        public static string LogPath
        {
            get
            {
                if (_logPath == null)
                {
                    string dir = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "DRBeach");
                    Directory.CreateDirectory(dir);
                    _logPath = Path.Combine(dir, "errors.log");
                }
                return _logPath;
            }
        }

        public static void Salva(Exception ex, string contesto = "")
        {
            try
            {
                var sb = new StringBuilder();
                sb.Append("[").Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Append("] ");
                if (!string.IsNullOrEmpty(contesto))
                    sb.Append(contesto).Append(" -- ");
                if (Program.OperatoreAttivo != null)
                    sb.Append("op=").Append(Program.OperatoreAttivo.Nominativo).Append(" -- ");
                if (ex != null)
                    sb.AppendLine(ex.ToString());
                else
                    sb.AppendLine("(exception null)");
                sb.AppendLine(new string('-', 80));

                lock (_lock)
                {
                    File.AppendAllText(LogPath, sb.ToString());
                }
            }
            catch
            {
                // last-resort: non far esplodere il logger stesso
            }
        }

        public static void Info(string messaggio)
        {
            try
            {
                string riga = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] INFO -- " + messaggio + Environment.NewLine;
                lock (_lock)
                {
                    File.AppendAllText(LogPath, riga);
                }
            }
            catch
            {
            }
        }
    }
}
