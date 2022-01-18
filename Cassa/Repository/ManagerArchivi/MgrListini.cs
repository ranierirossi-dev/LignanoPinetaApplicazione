using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Repository.Listini;
using System.Data.SqlClient;
using Repository.Pacchetti;

namespace Repository.ManagerArchivi
{
    public class MgrListini:IArchivi
    {
        private readonly Crud.ConnessioneSql conn;

        public MgrListini(string server, string database, string username, string password)
        {
            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder();
            sb.DataSource = server; sb.InitialCatalog = database; sb.UserID = username; sb.Password = password;
            conn = new Crud.ConnessioneSql(sb.ConnectionString);
        }

        public decimal GetTariffaPacchetto(Listino listino, Pacchetto pacchetto, Posizione posizione, DateTime dal, DateTime al)
        {
            List<SqlParameter> lp = new List<SqlParameter>
            {
                new SqlParameter("IDLISTINO", listino.ID),
                new SqlParameter("IDPACCHETTO", pacchetto.ID),
                new SqlParameter("IDPOSIZIONE", posizione.ID),
                new SqlParameter("DAL", dal),
                new SqlParameter("AL", al),
                new SqlParameter() { Direction = ParameterDirection.Output, DbType = DbType.Decimal, SqlDbType = SqlDbType.Money, ParameterName = "IMPORTO" }
            };
            using (SqlConnection Connessione = new SqlConnection(conn.ToString()))
            {
                SqlCommand cmd = new SqlCommand();
                try
                {
                    Connessione.Open();
                    cmd = Connessione.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;
                    cmd.CommandText = "dbo.GetImportiSingolo";
                    cmd.Parameters.AddRange(lp.ToArray());
                    cmd.ExecuteNonQuery();
                    return (decimal)cmd.Parameters["IMPORTO"].Value;
                }
                catch (Exception)
                {
                    return -1;
                }
            }
        }


        public void RicalcolaImportiVendita(int idvendita)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("IDVENDITA", idvendita));
            conn.GetReturnValueFromStoredInt("SetImportiVenditaDaListino", lp);
        }

        public void ImpostaImportoDettaglioVendita(int iddettaglio, decimal importo)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("@importo", importo));
            conn.ExecuteSql("UPDATE OCCUPAZIONE.DettagliVendita SET IMPORTO = @IMPORTO, LOCK_IMPORTO=1 WHERE ID = " + iddettaglio.ToString(), lp);
        }
        public decimal GetImportoCaparra(int idvendita)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("IDVENDITA", idvendita));
            return conn.GetReturnValueFromStoredDecimal("dbo.GetImportoCaparra", lp);
        }


        public List<Posizione> GetPosizioni()
        {
            return conn.GetDataTable("SELECT * FROM LISTINI.POSIZIONI WHERE ANNULLATO=0 ORDER BY SIGLA").TransformToList<Posizione>();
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

        private DataSet GetDatasetTariffe()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT * FROM LISTINI.Tariffe WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM LISTINI.Listini WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM Pacchetti.Pacchetti WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM LISTINI.STAGIONALITA WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM LISTINI.LunghezzaPeriodo WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM LISTINI.POSIZIONI WHERE ANNULLATO=0;");
            return conn.GetDataset(sb.ToString());
        }

        private DataSet GetDatasetTariffe(Listino listino, Pacchetto pacchetto)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT * FROM LISTINI.Tariffe WHERE IDLISTINO=@IDLISTINO AND @IDPACCHETTO=@IDPACCHETTO AND ANNULLATO=0;");
            sb.Append("SELECT * FROM LISTINI.Listini WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM Pacchetti.Pacchetti WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM LISTINI.STAGIONALITA WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM LISTINI.LunghezzaPeriodo WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM LISTINI.POSIZIONI WHERE ANNULLATO=0;");
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("IDLISTINO", listino.ID));
            lp.Add(new SqlParameter("IDPACCHETTO", listino.ID));            
            return conn.GetDataset(sb.ToString(),lp);
        }

        private DataSet GetDatasetTariffe(Listino listino)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT * FROM LISTINI.Tariffe WHERE IDLISTINO=@IDLISTINO AND ANNULLATO=0;");
            sb.Append("SELECT * FROM LISTINI.Listini WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM Pacchetti.Pacchetti WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM LISTINI.STAGIONALITA WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM LISTINI.LunghezzaPeriodo WHERE ANNULLATO=0;");
            sb.Append("SELECT * FROM LISTINI.POSIZIONI WHERE ANNULLATO=0;");
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("IDLISTINO", listino.ID));
            return conn.GetDataset(sb.ToString(), lp);
        }

        private List<Tariffa> GetListaTariffeFromDataSet(DataSet ds)
        {
            List<Tariffa> ltariffe = ds.Tables[0].TransformToList<Tariffa>();
            List<Listino> llistini = ds.Tables[1].TransformToList<Listino>();
            List<Pacchetto> lpacchetti = ds.Tables[2].TransformToList<Pacchetto>();
            List<Stagionalita> lstagionalita = ds.Tables[3].TransformToList<Stagionalita>();
            List<IntervalloGiorni> lintervalli = ds.Tables[4].TransformToList<IntervalloGiorni>();
            List<Posizione> lposizioni = ds.Tables[5].TransformToList<Posizione>();

            foreach (Tariffa tariffa in ltariffe)
            {
                if (llistini.Exists(l => l.ID == tariffa.Listino.ID))
                    tariffa.Listino = llistini.Single(l => l.ID == tariffa.Listino.ID);

                if (lpacchetti.Exists(l => l.ID == tariffa.Pacchetto.ID))
                    tariffa.Pacchetto = lpacchetti.Single(l => l.ID == tariffa.Pacchetto.ID);

                if (lstagionalita.Exists(l => l.ID == tariffa.Stagionalita.ID))
                    tariffa.Stagionalita = lstagionalita.Single(l => l.ID == tariffa.Stagionalita.ID);

                if (lintervalli.Exists(l => l.ID == tariffa.IntervalloGiorni.ID))
                    tariffa.IntervalloGiorni = lintervalli.Single(l => l.ID == tariffa.IntervalloGiorni.ID);

                if (lposizioni.Exists(l => l.ID == tariffa.Posizione.ID))
                    tariffa.Posizione = lposizioni.Single(l => l.ID == tariffa.Posizione.ID);

            }

            return ltariffe;
        }

        public List<Tariffa> GetTariffe()
        {
            return GetListaTariffeFromDataSet(GetDatasetTariffe());
        }

        public List<Tariffa> GetTariffe(Listino listino, Pacchetto pacchetto)
        {
            return GetListaTariffeFromDataSet(GetDatasetTariffe(listino,pacchetto));
        }
        public List<Tariffa> GetTariffe(Listino listino)
        {
            return GetListaTariffeFromDataSet(GetDatasetTariffe(listino));
        }

        public List<Listino> GetListini()
        {
            return conn.GetDataTable("SELECT * FROM LISTINI.Listini WHERE ANNULLATO=0 ORDER BY DESCRIZIONE").TransformToList<Listino>();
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
                if (typeof(T).Equals(typeof(Listino)))
                {
                    return Delete(record as Listino);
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
                if (typeof(T).Equals(typeof(Listino)))
                {
                    return Exist(record as Listino);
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
                if (typeof(T).Equals(typeof(Listino)))
                {
                    return Insert(record as Listino);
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
                if (typeof(T).Equals(typeof(Listino)))
                {
                    return Update(record as Listino);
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
        private bool Exist(Listino record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Listini.Listini WHERE ID=@ID", lp);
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
        private bool Delete(Listino record)
        {
            try
            {
                string st = "UPDATE Listini.Listini SET ANNULLATO=1  WHERE ID = @ID";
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
                string st = "UPDATE Listini.LunghezzaPeriodo SET DESCRIZIONE=@DESCRIZIONE, DA=@DA, A=@A, STAGIONALE=@STAGIONALE WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("DA", record.Da));
                lp.Add(new SqlParameter("A", record.A));
                lp.Add(new SqlParameter("STAGIONALE", record.Stagionale));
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
                string st = "UPDATE Listini.Posizioni SET SIGLA=@SIGLA, DESCRIZIONE=@DESCRIZIONE WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("SIGLA", record.Sigla));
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
                string st = "UPDATE Listini.Stagionalita SET DESCRIZIONE=@DESCRIZIONE, PRIORITA=@PRIORITA, STAGIONALE = @STAGIONALE, ANNO=@ANNO WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("PRIORITA", record.Priorita));
                lp.Add(new SqlParameter("STAGIONALE", record.Stagionale));
                lp.Add(new SqlParameter("ANNO", record.Anno));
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
                string st = "UPDATE Listini.Tariffe SET IDLISTINO=@IDLISTINO, IDPACCHETTO=@IDPACCHETTO, IDSTAGIONALITA=@IDSTAGIONALITA, IDLUNGHEZZAPERIODO=@IDLUNGHEZZAPERIODO, IDPOSIZIONE=@IDPOSIZIONE, IMPORTO=@IMPORTO, IMPORTOMEZZA=@IMPORTOMEZZA, DIVISORE=@DIVISORE WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDLISTINO", record.Listino.ID));
                lp.Add(new SqlParameter("IDPACCHETTO", record.Pacchetto.ID));
                lp.Add(new SqlParameter("IDSTAGIONALITA", record.Stagionalita.ID));
                lp.Add(new SqlParameter("IDLUNGHEZZAPERIODO", record.IntervalloGiorni.ID));
                lp.Add(new SqlParameter("IDPOSIZIONE", record.Posizione.ID));
                lp.Add(new SqlParameter("IMPORTO", record.Importo));
                lp.Add(new SqlParameter("IMPORTOMEZZA", record.ImportoMezza));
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
        private bool Update(Listino record)
        {
            try
            {
                string st = "UPDATE Listini.Listini SET DESCRIZIONE=@DESCRIZIONE WHERE ID = @ID";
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

        private bool Insert(IntervalloGiorni record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Listini.LunghezzaPeriodo (DESCRIZIONE, DA, A,STAGIONALE) VALUES (@DESCRIZIONE, @DA, @A,@STAGIONALE);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("DA", record.Da));
                lp.Add(new SqlParameter("A", record.A));
                lp.Add(new SqlParameter("STAGIONALE", record.Stagionale));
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
                sb.Append("INSERT INTO Listini.Posizioni (SIGLA, DESCRIZIONE) VALUES (@SIGLA, @DESCRIZIONE);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("SIGLA", record.Sigla));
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
                sb.Append("INSERT INTO Listini.Stagionalita (DESCRIZIONE,PRIORITA,STAGIONALE,ANNO) VALUES (@DESCRIZIONE,@PRIORITA,@STAGIONALE,@ANNO);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("PRIORITA", record.Priorita));
                lp.Add(new SqlParameter("STAGIONALE", record.Stagionale));
                lp.Add(new SqlParameter("ANNO", record.Anno));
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
                sb.Append("INSERT INTO Listini.Tariffe (IDLISTINO, IDPACCHETTO, IDSTAGIONALITA, IDLUNGHEZZAPERIODO, IDPOSIZIONE, IMPORTO, IMPORTOMEZZA, DIVISORE) VALUES (@IDLISTINO, @IDPACCHETTO, @IDSTAGIONALITA, @IDLUNGHEZZAPERIODO, @IDPOSIZIONE, @IMPORTO, @IMPORTOMEZZA, @DIVISORE);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDLISTINO", record.Listino.ID));
                lp.Add(new SqlParameter("IDPACCHETTO", record.Pacchetto.ID));
                lp.Add(new SqlParameter("IDSTAGIONALITA", record.Stagionalita.ID));
                lp.Add(new SqlParameter("IDLUNGHEZZAPERIODO", record.IntervalloGiorni.ID));
                lp.Add(new SqlParameter("IDPOSIZIONE", record.Posizione.ID));
                lp.Add(new SqlParameter("IMPORTO", record.Importo));
                lp.Add(new SqlParameter("IMPORTOMEZZA", record.ImportoMezza));
                lp.Add(new SqlParameter("DIVISORE", record.Divisore));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0]; 
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(Listino record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Listini.Listini (DESCRIZIONE) VALUES (@DESCRIZIONE);");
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
    }
}
