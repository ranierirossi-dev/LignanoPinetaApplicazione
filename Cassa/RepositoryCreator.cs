using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Cassa
{
    static public class RepositoryCreator
    {
        static public Repository.ManagerArchivi.MgrAnagrafiche repoAna = new Repository.ManagerArchivi.MgrAnagrafiche(Properties.Settings.Default.ServerSql, Properties.Settings.Default.DatabaseSql, Properties.Settings.Default.UsernameSql, Properties.Settings.Default.PasswordSql);
        static public Repository.ManagerArchivi.MgrListini repoTariffe = new Repository.ManagerArchivi.MgrListini(Properties.Settings.Default.ServerSql, Properties.Settings.Default.DatabaseSql, Properties.Settings.Default.UsernameSql, Properties.Settings.Default.PasswordSql);
        static public Repository.ManagerArchivi.MgrMappa repoMappa = new Repository.ManagerArchivi.MgrMappa(Properties.Settings.Default.ServerSql, Properties.Settings.Default.DatabaseSql, Properties.Settings.Default.UsernameSql, Properties.Settings.Default.PasswordSql);
        static public Repository.ManagerArchivi.MgrPacchetti repoPacchetti = new Repository.ManagerArchivi.MgrPacchetti(Properties.Settings.Default.ServerSql, Properties.Settings.Default.DatabaseSql, Properties.Settings.Default.UsernameSql, Properties.Settings.Default.PasswordSql);
        static public Repository.ManagerArchivi.MgrOccupazione repoOccupazione = new Repository.ManagerArchivi.MgrOccupazione(Properties.Settings.Default.ServerSql, Properties.Settings.Default.DatabaseSql, Properties.Settings.Default.UsernameSql, Properties.Settings.Default.PasswordSql);
    }
}
