using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using InserimentoPrezzi.Models;

namespace InserimentoPrezzi.Data
{
    public class OperatoreRepository
    {
        private readonly ConnessioneSql conn;

        public OperatoreRepository(string connectionString)
        {
            conn = new ConnessioneSql(connectionString);
        }

        public Operatore Login(string nominativo, string password)
        {
            const string sql =
                "SELECT TOP 1 ID, NOMINATIVO FROM ANAGRAFICHE.OPERATORI " +
                "WHERE ANNULLATO = 0 AND NOMINATIVO = @NOMINATIVO AND [PASSWORD] = @PASSWORD";

            var parametri = new List<SqlParameter>
            {
                new SqlParameter("NOMINATIVO", nominativo ?? string.Empty),
                new SqlParameter("PASSWORD", password ?? string.Empty)
            };

            DataTable dt = conn.GetDataTable(sql, parametri);
            if (dt.Rows.Count == 0) return null;

            return new Operatore
            {
                ID = (int)dt.Rows[0]["ID"],
                Nominativo = dt.Rows[0]["NOMINATIVO"].ToString()
            };
        }
    }
}
