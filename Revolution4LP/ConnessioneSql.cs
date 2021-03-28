using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Crud
{
    public class ConnessioneSql
    {
        private string StringaConnessione;
        public ConnessioneSql(string connectionString)
        {
            StringaConnessione = connectionString;
        }

        public int ExecuteSql(string testoSql)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                int ritorno;
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = testoSql;
                    ritorno = cmd.ExecuteNonQuery();
                    cmd = null;
                    return ritorno;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public int ExecuteSql(string testoSql, List<SqlParameter> parametri)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                int ritorno;
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = testoSql;
                    cmd.Parameters.AddRange(parametri.ToArray());
                    ritorno = cmd.ExecuteNonQuery();
                    cmd = null;
                    return ritorno;
                }
                catch (Exception)
                {
                    throw;
                }

            }
        }

        public DataSet GetDataset(string testoSql)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                DataSet ds;
                SqlDataAdapter da;
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = testoSql;
                    da = new SqlDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);
                    da = null;
                    cmd = null;
                    return ds;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public DataSet GetDataset(string testoSql, List<SqlParameter> parametri)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                DataSet ds;
                SqlDataAdapter da;
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = testoSql;
                    cmd.Parameters.AddRange(parametri.ToArray());
                    da = new SqlDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);
                    da = null;
                    cmd = null;
                    return ds;
                }
                catch (Exception)
                {
                    throw;
                }
            }


        }

        public DataSet GetDatasetFromStored(string nomeStored)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                DataSet ds;
                SqlDataAdapter da;
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = nomeStored;
                    da = new SqlDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);
                    da = null;
                    cmd = null;
                    return ds;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public DataSet GetDatasetFromStored(string nomeStored, List<SqlParameter> parametri)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                DataSet ds;
                SqlDataAdapter da;
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = nomeStored;
                    cmd.Parameters.AddRange(parametri.ToArray());
                    da = new SqlDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);
                    da = null;
                    cmd = null;
                    return ds;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public DataTable GetDataTable(string testoSql)
        {
            try
            {
                return GetDataset(testoSql).Tables[0];
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DataTable GetDataTable(string testoSql, List<SqlParameter> parametri)
        {
            try
            {
                return GetDataset(testoSql, parametri).Tables[0];
            }
            catch (Exception)
            {
                throw;
            }
        }

        public int GetReturnValueFromStoredInt(string nomeStored)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = nomeStored;
                    SqlParameter ret = new SqlParameter("RETURN", SqlDbType.Int);
                    ret.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(ret);
                    cmd.ExecuteNonQuery();
                    return (int)cmd.Parameters["RETURN"].Value;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public decimal GetReturnValueFromStoredDecimal(string nomeStored, List<SqlParameter> parametri)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = nomeStored;
                    SqlParameter ret = new SqlParameter("RETURN", SqlDbType.Decimal);
                    ret.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(ret);
                    cmd.Parameters.AddRange(parametri.ToArray());
                    cmd.ExecuteNonQuery();

                    return (decimal)cmd.Parameters["RETURN"].Value;
                }
                catch (Exception)
                {
                    throw;
                }

            }
        }


        public int GetReturnValueFromStoredInt(string nomeStored, List<SqlParameter> parametri)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = nomeStored;
                    SqlParameter ret = new SqlParameter("RETURN", SqlDbType.Int);
                    ret.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(ret);
                    cmd.Parameters.AddRange(parametri.ToArray());
                    cmd.ExecuteNonQuery();

                    return (int)cmd.Parameters["RETURN"].Value;
                }
                catch (Exception)
                {
                    throw;
                }

            }
        }

        public string GetReturnValueFromStoredString(string nomeStored)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = nomeStored;
                    SqlParameter ret = new SqlParameter("RETURN", SqlDbType.NVarChar);
                    ret.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(ret);
                    cmd.ExecuteNonQuery();

                    return (string)cmd.Parameters["RETURN"].Value;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public string GetReturnValueFromStoredString(string nomeStored, List<SqlParameter> parametri)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = nomeStored;
                    SqlParameter ret = new SqlParameter("RETURN", SqlDbType.NVarChar);
                    ret.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(ret);
                    cmd.Parameters.AddRange(parametri.ToArray());
                    cmd.ExecuteNonQuery();

                    return (string)cmd.Parameters["RETURN"].Value;
                }
                catch (Exception)
                {
                    throw;
                }
            }

        }

        public DateTime GetReturnValueFromStoredDate(string nomeStored)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = nomeStored;
                    SqlParameter ret = new SqlParameter("RETURN", SqlDbType.NVarChar);
                    ret.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(ret);
                    cmd.ExecuteNonQuery();

                    return (DateTime)cmd.Parameters["RETURN"].Value;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public DateTime GetReturnValueFromStoredDate(string nomeStored, List<SqlParameter> parametri)
        {
            using (SqlConnection Connessione = new SqlConnection(StringaConnessione))
            {
                SqlCommand cmd = new SqlCommand();
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = nomeStored;
                    SqlParameter ret = new SqlParameter("RETURN", SqlDbType.NVarChar);
                    ret.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(ret);
                    cmd.Parameters.AddRange(parametri.ToArray());
                    cmd.ExecuteNonQuery();

                    return (DateTime)cmd.Parameters["RETURN"].Value;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public override string ToString()
        {
            return this.StringaConnessione;
        }
    }
}


