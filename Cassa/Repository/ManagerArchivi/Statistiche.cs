using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ManagerArchivi
{
    public class Statistiche
    {
        private readonly Crud.ConnessioneSql conn;

        public Statistiche(string server, string database, string username, string password)
        {
            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder();
            sb.DataSource = server; sb.InitialCatalog = database; sb.UserID = username; sb.Password = password;
            conn = new Crud.ConnessioneSql(sb.ConnectionString);
        }

        public DataTable GetStatisticaPerNomeStored(string stored, DateTime dal, DateTime al)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("dal", dal));
            lp.Add(new SqlParameter("al", al));
            return conn.GetDatasetFromStored(stored, lp).Tables[0];
        }

    }
}
