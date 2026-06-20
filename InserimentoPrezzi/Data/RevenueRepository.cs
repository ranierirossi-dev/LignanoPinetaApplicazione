using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using InserimentoPrezzi.Models;

namespace InserimentoPrezzi.Data
{
    public class RevenueRepository
    {
        private readonly ConnessioneSql conn;

        public RevenueRepository(string connectionString)
        {
            conn = new ConnessioneSql(connectionString);
        }

        public List<string> GetDistinctCodes()
        {
            const string sql =
                "SELECT DISTINCT CODE FROM LISTINI.REVENUE " +
                "WHERE CODE IS NOT NULL AND LTRIM(RTRIM(CODE)) <> '' " +
                "ORDER BY CODE";

            DataTable dt = conn.GetDataTable(sql);
            var list = new List<string>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
            {
                list.Add(r["CODE"].ToString());
            }
            return list;
        }

        public List<GiornataPrezzo> GetByPeriodo(string code, string sub, DateTime dal, DateTime al)
        {
            const string sql =
                "SELECT DATA, INTERA, MEZZA FROM LISTINI.REVENUE " +
                "WHERE CODE = @CODE AND ISNULL(SUB,'') = ISNULL(@SUB,'') " +
                "AND DATA >= @DAL AND DATA <= @AL";

            var parametri = new List<SqlParameter>
            {
                new SqlParameter("CODE", (object)code ?? DBNull.Value),
                new SqlParameter("SUB", (object)sub ?? DBNull.Value),
                new SqlParameter("DAL", dal.Date),
                new SqlParameter("AL", al.Date)
            };

            DataTable dt = conn.GetDataTable(sql, parametri);
            var list = new List<GiornataPrezzo>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new GiornataPrezzo
                {
                    Data = ((DateTime)r["DATA"]).Date,
                    Intera = r["INTERA"] == DBNull.Value ? (decimal?)null : (decimal)r["INTERA"],
                    Mezza = r["MEZZA"] == DBNull.Value ? (decimal?)null : (decimal)r["MEZZA"]
                });
            }
            return list;
        }

        public void Salva(string code, string sub, DateTime data, decimal? intera, decimal? mezza)
        {
            const string sqlExists =
                "SELECT 1 FROM LISTINI.REVENUE " +
                "WHERE DATA = @DATA AND CODE = @CODE AND ISNULL(SUB,'') = ISNULL(@SUB,'')";

            var pExists = new List<SqlParameter>
            {
                new SqlParameter("DATA", data.Date),
                new SqlParameter("CODE", (object)code ?? DBNull.Value),
                new SqlParameter("SUB", (object)sub ?? DBNull.Value)
            };

            bool esiste = conn.GetDataTable(sqlExists, pExists).Rows.Count > 0;

            if (esiste)
            {
                const string sqlUpdate =
                    "UPDATE LISTINI.REVENUE SET INTERA = @INTERA, MEZZA = @MEZZA " +
                    "WHERE DATA = @DATA AND CODE = @CODE AND ISNULL(SUB,'') = ISNULL(@SUB,'')";

                var pUp = new List<SqlParameter>
                {
                    new SqlParameter("INTERA", (object)intera ?? DBNull.Value),
                    new SqlParameter("MEZZA", (object)mezza ?? DBNull.Value),
                    new SqlParameter("DATA", data.Date),
                    new SqlParameter("CODE", (object)code ?? DBNull.Value),
                    new SqlParameter("SUB", (object)sub ?? DBNull.Value)
                };
                conn.ExecuteSql(sqlUpdate, pUp);
            }
            else
            {
                const string sqlInsert =
                    "INSERT INTO LISTINI.REVENUE (DATA, CODE, SUB, INTERA, MEZZA) " +
                    "VALUES (@DATA, @CODE, @SUB, @INTERA, @MEZZA)";

                var pIns = new List<SqlParameter>
                {
                    new SqlParameter("DATA", data.Date),
                    new SqlParameter("CODE", (object)code ?? DBNull.Value),
                    new SqlParameter("SUB", (object)sub ?? DBNull.Value),
                    new SqlParameter("INTERA", (object)intera ?? DBNull.Value),
                    new SqlParameter("MEZZA", (object)mezza ?? DBNull.Value)
                };
                conn.ExecuteSql(sqlInsert, pIns);
            }
        }
    }
}
