using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Repository.ManagerArchivi;

namespace Repository.Proxy
{
    public class RepositoryCreator
    {
        public MgrAnagrafiche RepoAna;
        public MgrListini RepoTariffe;
        public MgrMappa RepoMappa;
        public MgrPacchetti RepoPacchetti;
        public MgrOccupazione RepoOccupazione;
        public MgrIncassi RepoIncassi;
        public Statistiche RepoStatistiche;

        public RepositoryCreator(string serverSql, string databaseSql, string usernameSql, string passwordSql)
        {
            RepoAna = new MgrAnagrafiche(serverSql, databaseSql, usernameSql, passwordSql);
            RepoTariffe = new MgrListini(serverSql, databaseSql, usernameSql, passwordSql);
            RepoMappa = new MgrMappa(serverSql, databaseSql, usernameSql, passwordSql);
            RepoPacchetti = new MgrPacchetti(serverSql, databaseSql, usernameSql, passwordSql);
            RepoOccupazione = new MgrOccupazione(serverSql, databaseSql, usernameSql, passwordSql);
            RepoIncassi = new MgrIncassi(serverSql, databaseSql, usernameSql, passwordSql);
            RepoStatistiche = new Statistiche(serverSql, databaseSql, usernameSql, passwordSql);
        }
    }
}
