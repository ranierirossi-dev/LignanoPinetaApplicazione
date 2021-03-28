using System;
using System.Linq;
using System.Windows.Forms;
using Repository.ManagerArchivi;
using System.IO;
using System.Diagnostics;
using System.Web.Script.Serialization;
using System.Data.SqlClient;

namespace DrBeachAdmin
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 


        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                ExistsConfigFile();
                SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder(configFile.ConnectionString);
                ProxyProgramma = new Repository.Proxy.ProxyArchivi(sb.DataSource, sb.InitialCatalog, sb.UserID, sb.Password);
            }
            catch (Exception ex)
            {
                //Server frm = new Server();
                //frm.ShowDialog();
                MessageBox.Show(ex.Message);
                MessageBox.Show("Apri il file di configurazione Config.json e verifica i parametri...", "RR Spiaggia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }



            Application.Run(new MDIParent1());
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
        static public Configurazione.Configurazione configFile { get; set; }

        static public Repository.Proxy.ProxyArchivi ProxyProgramma { get; set; }
    }
}
