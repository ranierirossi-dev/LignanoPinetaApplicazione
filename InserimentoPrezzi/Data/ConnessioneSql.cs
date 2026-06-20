using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace InserimentoPrezzi.Data
{
    public class ConnessioneSql
    {
        private readonly string stringaConnessione;

        public ConnessioneSql(string connectionString)
        {
            stringaConnessione = connectionString;
        }

        public int ExecuteSql(string testoSql, List<SqlParameter> parametri = null)
        {
            using (SqlConnection cn = new SqlConnection(stringaConnessione))
            using (SqlCommand cmd = cn.CreateCommand())
            {
                cn.Open();
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 180;
                cmd.CommandText = testoSql;
                if (parametri != null) cmd.Parameters.AddRange(parametri.ToArray());
                return cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetDataTable(string testoSql, List<SqlParameter> parametri = null)
        {
            using (SqlConnection cn = new SqlConnection(stringaConnessione))
            using (SqlCommand cmd = cn.CreateCommand())
            {
                cn.Open();
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 180;
                cmd.CommandText = testoSql;
                if (parametri != null) cmd.Parameters.AddRange(parametri.ToArray());
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
    }
}
