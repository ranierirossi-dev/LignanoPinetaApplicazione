using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Cassa.Forms;
using Repository.Anagrafiche;
using Repository.ManagerArchivi;
using Repository.Listini;
using Repository.Mappa;
using System.IO;
using System.Web.Script.Serialization;
using System.Data.SqlClient;
using System.Diagnostics;
using GemBox.Document;

namespace Cassa
{
    static class Program
    {

        public static string VoucherImpostato { get; set; }
        public static string DescrizionePackInVendita { get; set; }

        [STAThread]
        static void Main()
        {
            Program.VoucherImpostato = "";
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (s, e) => LogErrore.Salva(e.Exception, "UI ThreadException");
            AppDomain.CurrentDomain.UnhandledException += (s, e) => LogErrore.Salva(e.ExceptionObject as Exception, "AppDomain UnhandledException (terminating=" + e.IsTerminating + ")");

            try
            {
                ExistsConfigFile();
                SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder(configFile.ConnectionString);
                ProxyProgramma = new Repository.Proxy.ProxyArchivi(sb.DataSource, sb.InitialCatalog, sb.UserID, sb.Password);
                ClassePerOccupazione = new ClasseOccupazione(sb.DataSource, sb.InitialCatalog, sb.UserID, sb.Password);
                VenditaService = new Cassa.Servizi.VenditaService(ProxyProgramma);
                InputData = new InputDataSingola();
                LeggiParametri();
            }
            catch (Exception ex)
            {
                LogErrore.Salva(ex, "Program.Main: bootstrap fallito");
                MessageBox.Show(ex.Message);
                MessageBox.Show("Apri il file di configurazione Config.json e verifica i parametri...", "RR Spiaggia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            Application.Run(new Login());
        }
        public static void ShowConfigFile()
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            string filepath = path + "Config.json";
            Process myProcess = new Process();
            myProcess.StartInfo.UseShellExecute = true;
            // You can start any process, HelloWorld is a do-nothing example.
            myProcess.StartInfo.FileName = filepath;
            myProcess.StartInfo.CreateNoWindow = true;
            myProcess.Start();
        }
        public static void ExistsConfigFile()
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            string filepath = path + "Config.json";
            try
            {
                if (!File.Exists(filepath))
                {
                    Configurazione.Configurazione c = new Configurazione.Configurazione
                    {
                        ConnectionString = "Server=172.16.1.101;Database=DW;User Id=password;Password=prgisteshotelsql;",
                        InizioStagione = new DateTime(2000, 05, 01),
                        FineStagione = new DateTime(2000, 09, 30),
                        FontGriglia = new System.Drawing.Font("Calibri", 10),
                        Listino = "PRIVATO",
                        Operatore = "stefania",
                        PuntoVendita = "sede",
                        ScontrinoParlante = true,
                        StampanteBolletta = "STMP"
                    };

                    JavaScriptSerializer js = new JavaScriptSerializer();
                    string jsonData = js.Serialize(c);
                    using (StreamWriter sw = File.CreateText(filepath))
                    {
                        sw.Write(jsonData);
                        configFile = c;
                    }
                }
                else
                {
                    string jsonConfig = File.ReadAllText(filepath);
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    configFile = js.Deserialize<Configurazione.Configurazione>(jsonConfig);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static string PrefissoFilePdf()
        {
            try
            {
                return DateTime.Now.ToString("yyyyMMdd-HHmmss-") + Program.OperatoreAttivo.Nominativo + "-" + Program.PuntoVenditaSelezionato.Insegna;
            }
            catch (Exception)
            {

                return DateTime.Now.ToString("yyyyMMdd-HHmmss");
            }
            
        }
        public static void VerificaEsistenzaTemplate(string NomeTemplate)
        {
            string filepath =Path.Combine(ParametriGlobali.PathTemplates, NomeTemplate);
            try
            {
                if (!File.Exists(filepath))
                {
                    ComponentInfo.SetLicense("DEFR-0NDE-HT7P-JZE5");


                    var document = new DocumentModel();


                    // Add new section with two paragraphs, containing some text and symbols.
                    document.Sections.Add(
                        new Section(document,
                            new Paragraph(document, new Run(document, "Il modello che avete cercato non è presente nella cartella.")),
                            new Paragraph(document, "Nome modello: " + NomeTemplate),
                            new Paragraph(document, "Percorso: " + ParametriGlobali.PathTemplates)));

                    document.Save(filepath);

                    Cassa.Stampa.Preview frm = new Stampa.Preview
                    {
                        NomeStampa = NomeTemplate,
                        Documento = document
                    };
                    frm.Show();

                }
                else
                {

                }
            }
            catch (Exception)
            {

            }
        }
        public static void LeggiParametri()
        {
            List<Parametro> par = Program.ProxyProgramma.RepositoryAttivo.RepoAna.GetParametri();
            Parametro p;

            p = par.Find(x => x.Nome.ToLower() == "colorelibero"); if (p != null) ParametriGlobali.ColoreLibero = ColorFromString(p.Valore_Testo);
            p = par.Find(x => x.Nome.ToLower() == "coloreoccupato"); if (p != null) ParametriGlobali.ColoreOccupato = ColorFromString(p.Valore_Testo);
            p = par.Find(x => x.Nome.ToLower() == "colorepagato"); if (p != null) ParametriGlobali.ColorePagato = ColorFromString(p.Valore_Testo);
            p = par.Find(x => x.Nome.ToLower() == "coloreparzialmentepagato"); if (p != null) ParametriGlobali.ColoreParzialmentePagato = ColorFromString(p.Valore_Testo);
            p = par.Find(x => x.Nome.ToLower() == "colorenonpagato"); if (p != null) ParametriGlobali.ColoreNonPagato = ColorFromString(p.Valore_Testo);
            p = par.Find(x => x.Nome.ToLower() == "colorepagatointernet"); if (p != null) ParametriGlobali.ColorePagatoInternet = ColorFromString(p.Valore_Testo);
            p = par.Find(x => x.Nome.ToLower() == "coloreparzialmentepagatointernet"); if (p != null) ParametriGlobali.ColoreParzialmentePagatoInternet = ColorFromString(p.Valore_Testo);
            p = par.Find(x => x.Nome.ToLower() == "coloreprovvisoria"); if (p != null) ParametriGlobali.ColoreProvvisoria = ColorFromString(p.Valore_Testo);

            p = par.Find(x => x.Nome.ToLower() == "pathpdfs");
            if (p != null)
            { ParametriGlobali.PathPdfs = p.Valore_Testo; }
            else
            {
                if (!Directory.Exists(Path.Combine(Application.StartupPath, "pdfs")))
                {
                    Directory.CreateDirectory(Path.Combine(Application.StartupPath, "pdfs"));
                }
                ParametriGlobali.PathPdfs = Path.Combine(Application.StartupPath, "pdfs");
            }

            p = par.Find(x => x.Nome.ToLower() == "pathtemplates");
            if (p != null)
            { ParametriGlobali.PathTemplates = p.Valore_Testo; }
            else
            {
                if (!Directory.Exists(Path.Combine(Application.StartupPath, "templates")))
                {
                    Directory.CreateDirectory(Path.Combine(Application.StartupPath, "templates"));
                }
                ParametriGlobali.PathTemplates = Path.Combine(Application.StartupPath, "templates");
            }



        }
        static public System.Drawing.Color ColorFromString(string valore)
        {
            try
            {
                string[] valori = valore.Split(',');
                return System.Drawing.Color.FromArgb(Convert.ToInt32(valori[0]), Convert.ToInt32(valori[1]), Convert.ToInt32(valori[2]), Convert.ToInt32(valori[3]));
            }
            catch (Exception)
            {
                return System.Drawing.Color.White;
                
            }
        }

        static public InputDataSingola InputData;
        static public PuntoVendita PuntoVenditaSelezionato { get; set; }
        static public Operatore OperatoreAttivo { get; set; }
        static public Listino ListinoInUso { get; set; }
        static public Repository.Proxy.ProxyArchivi ProxyProgramma;
        static public ClasseOccupazione ClassePerOccupazione;
        static public Cassa.Servizi.VenditaService VenditaService;
        static public Settore SettoreAttivo { get; set; }
        static public Configurazione.Configurazione configFile { get; set; }
    }
}
