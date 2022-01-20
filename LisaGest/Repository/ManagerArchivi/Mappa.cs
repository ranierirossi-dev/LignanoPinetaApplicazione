using System.Data;
using System.Data.SqlClient;
using Repository.Mappa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Repository.Listini;

namespace Repository.ManagerArchivi
{
    public class Mappa: IArchivi
    {
        private readonly ClasseDatiIstes.ConnessioneSql conn = ClasseDatiIstes.ConnessioneSql.Instance();

        public Mappa()
        {
            conn.Database = Properties.Settings.Default.DatabaseSql;
            conn.Server = Properties.Settings.Default.ServerSql;
            conn.UserName = Properties.Settings.Default.UsernameSql;
            conn.Password = Properties.Settings.Default.PasswordSql;
        }

        public List<Zona> GetZone()
        {
            try
            {
                List<Zona> zone = conn.GetDataTable("SELECT * FROM MAPPA.ZONE WHERE ANNULLATO=0 ORDER BY DESCRIZIONE").TransformToList<Zona>();
                List<Settore> settori = conn.GetDataTable("SELECT * FROM MAPPA.SETTORI WHERE ANNULLATO=0 ORDER BY DESCRIZIONE").TransformToList<Settore>();
                foreach (Zona zona in zone)
                {
                    if (settori.Exists(s => s.Zona.ID == zona.ID))
                    {
                        zona.Settori = settori.Where(s => s.Zona.ID == zona.ID).ToList();
                        zona.Settori.ForEach(s => s.Zona = zona);
                    }
                }
                return zone;
            }
            catch (Exception)
            {
                throw;
            }
            
        }

        public List<Posto> GetPosti(Settore s)
        {
            string st = "SELECT * FROM MAPPA.POSTI WHERE ANNULLATO=0 AND IDSETTORE = " + s.ID.ToString() + ";";
            st += "select * from mappa.settori where ANNULLATO=0 AND id = " + s.ID.ToString() + ";";
            st += "select * from Listini.Posizioni WHERE ANNULLATO=0;";

            DataSet ds = conn.GetDataset(st);

            List<Posto> lp = ds.Tables[0].TransformToList<Posto>();
            List<Settore> ls = ds.Tables[1].TransformToList<Settore>();
            List<Posizione> lpos = ds.Tables[2].TransformToList<Posizione>();

            lp.ForEach(p => 
            {
                p.Settore = ls[0];
                p.Posizione = lpos.DefaultIfEmpty(new Posizione() { ID=1 }).SingleOrDefault(pos => pos.ID == p.Posizione.ID);
            });


            return lp;
        }


        public void CreateTable<T>()
        {
            // TODO: Implement this method
            throw new NotImplementedException();
        }

        public void Save<T>(T record)
        {
            try
            {
                if (Exists(record))
                {
                    Update(record);
                }
                else
                {
                    Insert(record);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Save<T>(List<T> lista)
        {
            try
            {
                foreach (T item in lista)
                {
                    Save(item);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Delete<T>(T record)
        {
            try
            {
                if (typeof(T).Equals(typeof(Zona)))
                {
                    return Delete(record as Zona);
                }
                if (typeof(T).Equals(typeof(Settore)))
                {
                    return Delete(record as Settore);
                }
                if (typeof(T).Equals(typeof(Posto)))
                {
                    return Delete(record as Posto);
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Delete<T>(List<T> deleteList)
        {
            foreach (T item in deleteList)
            {
                Delete(item);
            }
        }

        public bool Exists<T>(T record)
        {
            try
            {
                if (typeof(T).Equals(typeof(Zona)))
                {
                    return Exist(record as Zona);
                }
                if (typeof(T).Equals(typeof(Settore)))
                {
                    return Exist(record as Settore);
                }
                if (typeof(T).Equals(typeof(Posto)))
                {
                    return Exist(record as Posto);
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Insert<T>(T record)
        {
            try
            {

                if (typeof(T).Equals(typeof(Zona)))
                {
                    return Insert(record as Zona);
                }
                if (typeof(T).Equals(typeof(Settore)))
                {
                    return Insert(record as Settore);
                }
                if (typeof(T).Equals(typeof(Posto)))
                {
                    return Insert(record as Posto);
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Update<T>(T record)
        {
            try
            {
                if (typeof(T).Equals(typeof(Zona)))
                {
                    return Update(record as Zona);
                }
                if (typeof(T).Equals(typeof(Settore)))
                {
                    return Update(record as Settore);
                }
                if (typeof(T).Equals(typeof(Posto)))
                {
                    return Update(record as Posto);
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        ////////////////////
        private bool Exist(Zona record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Mappa.Zone WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Settore record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Mappa.Settori WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Posto record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("IDSETTORE", record.Settore.ID));
            lp.Add(new SqlParameter("RIGA", record.Riga));
            lp.Add(new SqlParameter("COLONNA", record.Colonna));
            DataTable dt = conn.GetDataTable("SELECT * FROM Mappa.Posti WHERE IDSETTORE=@IDSETTORE AND RIGA = @RIGA AND COLONNA = @COLONNA", lp);
            return dt.Rows.Count > 0 ? true : false;
        }

        private bool Delete(Zona record)
        {
            try
            {
                string st = "UPDATE Mappa.Zone SET ANNULLATO = 1 WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("ID", record.ID));
                conn.ExecuteSql(st, lp);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private bool Delete(Settore record)
        {
            try
            {
                string st = "UPDATE Mappa.Settori  SET ANNULLATO = 1 WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("ID", record.ID));
                conn.ExecuteSql(st, lp);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private bool Delete(Posto record)
        {
            try
            {
                string st = "UPDATE Mappa.Posti  SET ANNULLATO = 1 WHERE IDSETTORE = @IDSETTORE AND RIGA=@RIGA AND COLONNA=@COLONNA";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDSETTORE", record.Settore.ID));
                lp.Add(new SqlParameter("RIGA", record.Riga));
                lp.Add(new SqlParameter("COLONNA", record.Colonna));
                conn.ExecuteSql(st, lp);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private bool Update(Zona record)
        {
            try
            {
                string st = "";
                st += " UPDATE Mappa.Zone SET DESCRIZIONE = @DESCRIZIONE WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("ID", record.ID));
                if (conn.ExecuteSql(st, lp) == 0)
                    return false;
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Update(Settore record)
        {
            try
            {
                string st = "UPDATE Mappa.Settori SET IDZONA=@IDZONA, DESCRIZIONE = @DESCRIZIONE, RIGHE=@RIGHE, COLONNE=@COLONNE WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDZONA", record.Zona.ID));
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("RIGHE", record.Righe));
                lp.Add(new SqlParameter("COLONNE", record.Colonne));
                lp.Add(new SqlParameter("ID", record.ID));
                if (conn.ExecuteSql(st, lp) == 0)
                    return false;
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Update(Posto record)
        {
            try
            {
                string st = "UPDATE Mappa.Posti SET IDPOSIZIONE=@IDPOSIZIONE, INSEGNA=@INSEGNA, VISIBILE=@VISIBILE, CX=@CX, CY=@CY WHERE IDSETTORE = @IDSETTORE AND RIGA=@RIGA AND COLONNA=@COLONNA";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDPOSIZIONE", record.Posizione.ID));
                lp.Add(new SqlParameter("INSEGNA", record.Insegna));
                lp.Add(new SqlParameter("VISIBILE", record.Visibile));
                lp.Add(new SqlParameter("CX", record.Cx));
                lp.Add(new SqlParameter("CY", record.Cy));
                lp.Add(new SqlParameter("IDSETTORE", record.Settore.ID));
                lp.Add(new SqlParameter("RIGA", record.Riga));
                lp.Add(new SqlParameter("COLONNA", record.Colonna));
                if (conn.ExecuteSql(st, lp) == 0)
                    return false;
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private bool Insert(Zona record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Mappa.Zone (DESCRIZIONE) VALUES (@DESCRIZIONE);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0]; 
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(Settore record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Mappa.Settori (IDZONA, DESCRIZIONE, RIGHE, COLONNE) VALUES (@IDZONA, @DESCRIZIONE, @RIGHE, @COLONNE);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDZONA", record.Zona.ID));
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("RIGHE", record.Righe));
                lp.Add(new SqlParameter("COLONNE", record.Colonne));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0]; 
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(Posto record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Mappa.Posti (IDPOSIZIONE, IDSETTORE, RIGA, COLONNA, INSEGNA, VISIBILE, CX, CY) VALUES (@IDPOSIZIONE, @IDSETTORE, @RIGA, @COLONNA, @INSEGNA, @VISIBILE, @CX, @CY);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDPOSIZIONE", record.Posizione.ID));
                lp.Add(new SqlParameter("IDSETTORE", record.Settore.ID));
                lp.Add(new SqlParameter("RIGA", record.Riga));
                lp.Add(new SqlParameter("COLONNA", record.Colonna));
                lp.Add(new SqlParameter("INSEGNA", record.Insegna));
                lp.Add(new SqlParameter("VISIBILE", record.Visibile));
                lp.Add(new SqlParameter("CX", record.Cx));
                lp.Add(new SqlParameter("CY", record.Cy));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0]; 
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
