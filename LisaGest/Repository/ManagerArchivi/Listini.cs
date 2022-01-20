using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Repository.Listini;
using System.Data.SqlClient;

namespace Repository.ManagerArchivi
{
    public class Listini:IArchivi
    {

        private readonly ClasseDatiIstes.ConnessioneSql conn = ClasseDatiIstes.ConnessioneSql.Instance();

        public Listini()
        {
            conn.Database = Properties.Settings.Default.DatabaseSql;
            conn.Server = Properties.Settings.Default.ServerSql;
            conn.UserName = Properties.Settings.Default.UsernameSql;
            conn.Password = Properties.Settings.Default.PasswordSql;
        }

        public List<Posizione> GetPosizioni()
        {
            return conn.GetDataTable("SELECT * FROM LISTINI.POSIZIONI WHERE ANNULLATO=0 ORDER BY DESCRIZIONE").TransformToList<Posizione>();
        }

        public List<Stagionalita> GetStagionalita()
        {
            List<Stagionalita> ls = conn.GetDataTable("SELECT * FROM LISTINI.STAGIONALITA WHERE ANNULLATO=0 ORDER BY PRIORITA, DESCRIZIONE").TransformToList<Stagionalita>();
            List<Periodi> lp = conn.GetDataTable("SELECT * FROM LISTINI.STAGIONALITAPERIODI WHERE ANNULLATO=0 ORDER BY DAL").TransformToList<Periodi>();
            foreach (Stagionalita s in ls)
            {
                if (lp.Exists(p => p.Stagionalita.ID == s.ID))
                {
                    s.Periodi = lp.Where(p => p.Stagionalita.ID == s.ID).ToList();
                    s.Periodi.ForEach(p => p.Stagionalita = s);
                }
            }
            return ls;
        }

        public List<IntervalloGiorni> GetIntervalloGiorni()
        {
            return conn.GetDataTable("SELECT * FROM LISTINI.LunghezzaPeriodo WHERE ANNULLATO=0 ORDER BY DESCRIZIONE").TransformToList<IntervalloGiorni>();
        }

        public List<Tariffa> GetTariffe()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT * FROM LISTINI.Tariffe WHERE ANNULLATO=0 ORDER BY DESCRIZIONE;");
            sb.Append("SELECT * FROM LISTINI.POSIZIONI WHERE ANNULLATO=0 ORDER BY DESCRIZIONE;");
            sb.Append("SELECT * FROM LISTINI.STAGIONALITA WHERE ANNULLATO=0 ORDER BY PRIORITA, DESCRIZIONE;");
            sb.Append("SELECT * FROM LISTINI.LunghezzaPeriodo WHERE ANNULLATO=0 ORDER BY DESCRIZIONE;");


            return conn.GetDataTable(sb.ToString()).TransformToList<Tariffa>();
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
                if (typeof(T).Equals(typeof(IntervalloGiorni)))
                {
                    return Delete(record as IntervalloGiorni);
                }
                if (typeof(T).Equals(typeof(Posizione)))
                {
                    return Delete(record as Posizione);
                }
                if (typeof(T).Equals(typeof(Stagionalita)))
                {
                    return Delete(record as Stagionalita);
                }
                if (typeof(T).Equals(typeof(Periodi)))
                {
                    return Delete(record as Periodi);
                }
                if (typeof(T).Equals(typeof(Tariffa)))
                {
                    return Delete(record as Tariffa);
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
                if (typeof(T).Equals(typeof(IntervalloGiorni)))
                {
                    return Exist(record as IntervalloGiorni);
                }
                if (typeof(T).Equals(typeof(Posizione)))
                {
                    return Exist(record as Posizione);
                }
                if (typeof(T).Equals(typeof(Stagionalita)))
                {
                    return Exist(record as Stagionalita);
                }
                if (typeof(T).Equals(typeof(Periodi)))
                {
                    return Exist(record as Periodi);
                }
                if (typeof(T).Equals(typeof(Tariffa)))
                {
                    return Exist(record as Tariffa);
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

                if (typeof(T).Equals(typeof(IntervalloGiorni)))
                {
                    return Insert(record as IntervalloGiorni);
                }
                if (typeof(T).Equals(typeof(Posizione)))
                {
                    return Insert(record as Posizione);
                }
                if (typeof(T).Equals(typeof(Stagionalita)))
                {
                    return Insert(record as Stagionalita);
                }
                if (typeof(T).Equals(typeof(Periodi)))
                {
                    return Insert(record as Periodi);
                }
                if (typeof(T).Equals(typeof(Tariffa)))
                {
                    return Insert(record as Tariffa);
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
                if (typeof(T).Equals(typeof(IntervalloGiorni)))
                {
                    return Update(record as IntervalloGiorni);
                }
                if (typeof(T).Equals(typeof(Posizione)))
                {
                    return Update(record as Posizione);
                }
                if (typeof(T).Equals(typeof(Stagionalita)))
                {
                    return Update(record as Stagionalita);
                }
                if (typeof(T).Equals(typeof(Periodi)))
                {
                    return Update(record as Periodi);
                }
                if (typeof(T).Equals(typeof(Tariffa)))
                {
                    return Update(record as Tariffa);
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private bool Exist(IntervalloGiorni record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Listini.LunghezzaPeriodo WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Posizione record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Listini.Posizioni WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Stagionalita record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Listini.Stagionalita WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Periodi record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Listini.StagionalitaPeriodi WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Tariffa record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Listini.Tariffe WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }

        private bool Delete(IntervalloGiorni record)
        {
            try
            {
                string st = "UPDATE Listini.LunghezzaPeriodo SET ANNULLATO=1 WHERE ID = @ID";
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
        private bool Delete(Posizione record)
        {
            try
            {
                string st = "UPDATE Listini.Posizioni SET ANNULLATO=1  WHERE ID = @ID";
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
        private bool Delete(Stagionalita record)
        {
            try
            {
                string st = "UPDATE Listini.Stagionalita SET ANNULLATO=1  WHERE ID = @ID";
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
        private bool Delete(Periodi record)
        {
            try
            {
                string st = "UPDATE Listini.StagionalitaPeriodi SET ANNULLATO=1  WHERE ID = @ID";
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
        private bool Delete(Tariffa record)
        {
            try
            {
                string st = "UPDATE Listini.Tariffe  SET ANNULLATO=1 WHERE ID = @ID";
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

        private bool Update(IntervalloGiorni record)
        {
            try
            {
                string st = "UPDATE Listini.LunghezzaPeriodo SET DESCRIZIONE=@DESCRIZIONE, DA=@DA, A=@A WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("DA", record.Da));
                lp.Add(new SqlParameter("A", record.A));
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
        private bool Update(Posizione record)
        {
            try
            {
                string st = "UPDATE Listini.Posizioni SET DESCRIZIONE=@DESCRIZIONE WHERE ID = @ID";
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
        private bool Update(Stagionalita record)
        {
            try
            {
                string st = "UPDATE Listini.Stagionalita SET DESCRIZIONE=@DESCRIZIONE, PRIORITA=@PRIORITA WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("PRIORITA", record.Priorita));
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
        private bool Update(Periodi record)
        {
            try
            {
                string st = "UPDATE Listini.StagionalitaPeriodi SET DAL=@DAL, AL=@AL, IDSTAGIONALITA=@IDSTAGIONALITA WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DAL", record.Dal));
                lp.Add(new SqlParameter("AL", record.Al));
                lp.Add(new SqlParameter("IDSTAGIONALITA", record.Stagionalita.ID));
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
        private bool Update(Tariffa record)
        {
            try
            {
                string st = "UPDATE Listini.Tariffe SET IDPACCHETTO=@IDPACCHETTO, IDSTAGIONALITA=@IDSTAGIONALITA, IDLUNGHEZZAPERIODO=@IDLUNGHEZZAPERIODO, IDPOSIZIONE=@IDPOSIZIONE, IMPORTO=@IMPORTO, DIVISORE=@DIVISORE WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDPACCHETTO", record.Pacchetto.ID));
                lp.Add(new SqlParameter("IDSTAGIONALITA", record.Stagionalita.ID));
                lp.Add(new SqlParameter("IDLUNGHEZZAPERIODO", record.IntervalloGiorni.ID));
                lp.Add(new SqlParameter("IDPOSIZIONE", record.Posizione.ID));
                lp.Add(new SqlParameter("IMPORTO", record.Importo));
                lp.Add(new SqlParameter("DIVISORE", record.Divisore));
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

        private bool Insert(IntervalloGiorni record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Listini.LunghezzaPeriodo (DESCRIZIONE, DA, A) VALUES (@DESCRIZIONE, @DA, @A);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("DA", record.Da));
                lp.Add(new SqlParameter("A", record.A));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0]; 
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(Posizione record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Listini.Posizioni (DESCRIZIONE) VALUES (@DESCRIZIONE);");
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
        private bool Insert(Stagionalita record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Listini.Stagionalita (DESCRIZIONE,PRIORITA) VALUES (@DESCRIZIONE,@PRIORITA);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("PRIORITA", record.Priorita));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0]; 
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(Periodi record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Listini.StagionalitaPeriodi (DAL,AL,IDSTAGIONALITA) VALUES (@DAL,@AL,@IDSTAGIONALITA);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DAL", record.Dal));
                lp.Add(new SqlParameter("AL", record.Al));
                lp.Add(new SqlParameter("IDSTAGIONALITA", record.Stagionalita.ID));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0]; 
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(Tariffa record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Listini.Tariffe (IDPACCHETTO, IDSTAGIONALITA, IDLUNGHEZZAPERIODO, IDPOSIZIONE, IMPORTO, DIVISORE) VALUES (@IDPACCHETTO, @IDSTAGIONALITA, @IDLUNGHEZZAPERIODO, @IDPOSIZIONE, @IMPORTO, @DIVISORE);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDPACCHETTO", record.Pacchetto.ID));
                lp.Add(new SqlParameter("IDSTAGIONALITA", record.Stagionalita.ID));
                lp.Add(new SqlParameter("IDLUNGHEZZAPERIODO", record.IntervalloGiorni.ID));
                lp.Add(new SqlParameter("IDPOSIZIONE", record.Posizione.ID));
                lp.Add(new SqlParameter("IMPORTO", record.Importo));
                lp.Add(new SqlParameter("DIVISORE", record.Divisore));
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
