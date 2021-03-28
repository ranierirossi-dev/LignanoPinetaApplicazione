using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Repository.Anagrafiche;
using Repository.ManagerArchivi;
using Repository.Listini;
using Repository.Mappa;
using Repository.Incassi;
using Statistiche.Forms.;

namespace Statistiche
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                ProxyProgramma = new Repository.Proxy.ProxyArchivi(Properties.Settings.Default.ServerSql, Properties.Settings.Default.DatabaseSql, Properties.Settings.Default.UsernameSql, Properties.Settings.Default.PasswordSql);
                ClassePerOccupazione = new ClasseOccupazione(Properties.Settings.Default.ServerSql, Properties.Settings.Default.DatabaseSql, Properties.Settings.Default.UsernameSql, Properties.Settings.Default.PasswordSql);
                ClassePerLeStampe = new ClasseStampe(Properties.Settings.Default.ServerSql, Properties.Settings.Default.DatabaseSql, Properties.Settings.Default.UsernameSql, Properties.Settings.Default.PasswordSql);
                InputData = new InputDataSingola();
            }
            catch (Exception)
            {
                Server frm = new Server();
                frm.ShowDialog();
                ProxyProgramma = new Repository.Proxy.ProxyArchivi(Properties.Settings.Default.ServerSql, Properties.Settings.Default.DatabaseSql, Properties.Settings.Default.UsernameSql, Properties.Settings.Default.PasswordSql);
                ClassePerOccupazione = new ClasseOccupazione(Properties.Settings.Default.ServerSql, Properties.Settings.Default.DatabaseSql, Properties.Settings.Default.UsernameSql, Properties.Settings.Default.PasswordSql);
                ClassePerLeStampe = new ClasseStampe(Properties.Settings.Default.ServerSql, Properties.Settings.Default.DatabaseSql, Properties.Settings.Default.UsernameSql, Properties.Settings.Default.PasswordSql);
            }
            Application.Run(new Login());
        }

        static public InputDataSingola InputData;
        static public PuntoVendita PuntoVenditaSelezionato { get; set; }
        static public Operatore OperatoreAttivo { get; set; }
        static public Listino ListinoInUso { get; set; }
        static public Repository.Proxy.ProxyArchivi ProxyProgramma; 
        static public ClasseOccupazione ClassePerOccupazione;
        static public Settore SettoreAttivo { get; set; }
        static public ClasseStampe ClassePerLeStampe;

        static public TipoIncasso tiSaldo { get { return ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower() == "saldo"); } }
        static public TipoIncasso tiAcconto { get { return ProxyProgramma.TipoIncasso.Find(x => x.Descrizione.ToLower() == "acconto"); } }

    }
}
