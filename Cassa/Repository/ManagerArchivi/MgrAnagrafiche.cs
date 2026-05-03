using System.Data;
using System.Data.SqlClient;
using System.Text;
using Repository.Anagrafiche;
using System;
using System.Collections.Generic;
using System.Linq;
using Repository.Mappa;
using Crud;

namespace Repository.ManagerArchivi
{
    public class MgrAnagrafiche: IArchivi
    {
        private readonly Crud.ConnessioneSql conn;

        public MgrAnagrafiche(string server, string database, string username, string password)
        {
            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder();
            sb.DataSource = server; sb.InitialCatalog = database; sb.UserID = username; sb.Password = password;
            conn = new Crud.ConnessioneSql(sb.ConnectionString);
        }

        public List<Parametro> GetParametri()
        {
            return conn.GetDataTable("SELECT * FROM Configurazione.Parametri").DataTableToList<Parametro>();
        }

        public List<Convenzione> GetConvenzioni()
        {
            return conn.GetDataTable("SELECT * FROM ANAGRAFICHE.CONVENZIONI WHERE ANNULLATO=0 ORDER BY INSEGNA").TransformToList<Convenzione>();
        }
        public List<Operatore> GetOperatori()
        {
            string st = "SELECT * FROM ANAGRAFICHE.OPERATORI WHERE ANNULLATO=0 ORDER BY NOMINATIVO; SELECT * FROM ANAGRAFICHE.OPERATORIPUNTOVENDITA WHERE ANNULLATO=0";
            DataSet ds = conn.GetDataset(st);
            List<Operatore> operatori = ds.Tables[0].DataTableToList<Operatore>();
            List<PuntoVendita> punti = GetPuntivendita();
            List<OperatorePuntoVendita> opvs = ds.Tables[1].TransformToList<OperatorePuntoVendita>();

            foreach (Operatore item in operatori)
            {
                foreach (OperatorePuntoVendita pvs in opvs.Where(x => x.Operatore.ID == item.ID))
                {
                    item.PuntiVendita.AddRange(punti.Where(s => s.ID == pvs.PuntoVendita.ID).ToList());
                }
            }
            return operatori.OrderBy(x=> x.Nominativo).ToList();
        }
        public List<Bagnino> GetBagnini()
        {
            string st = "SELECT * FROM ANAGRAFICHE.BAGNINI WHERE ANNULLATO=0 ORDER BY NOMINATIVO;";
            DataSet ds = conn.GetDataset(st);
            List<Bagnino> bagnini = ds.Tables[0].TransformToList<Bagnino>();

            return bagnini;
        }
        public List<PuntoVendita> GetPuntivendita()
        {
            string st = "SELECT * FROM ANAGRAFICHE.PUNTIVENDITA WHERE ANNULLATO=0 ORDER BY INSEGNA; ";
            st+= "SELECT * FROM Mappa.PuntoVenditaSettore; ";
            st += "SELECT * FROM Mappa.Settori WHERE ANNULLATO=0;";
            st+=" SELECT * FROM MAPPA.ZONE WHERE ANNULLATO=0";

            DataSet ds = conn.GetDataset(st);
            List<PuntoVendita> punti = ds.Tables[0].TransformToList<PuntoVendita>();
            List<PuntoVenditaSettore> psett = ds.Tables[1].TransformToList<PuntoVenditaSettore>();
            List<Settore> settori = ds.Tables[2].TransformToList<Settore>();
            List<Zona> zone = ds.Tables[3].TransformToList<Zona>();

            foreach (Settore s in settori)
            {
                if (zone.Exists(z => z.Equals(s.Zona)))
                { s.Zona = zone.Single(z => z.Equals(s.Zona)); }
            }
            foreach (PuntoVendita item in punti)
            {
                foreach (PuntoVenditaSettore pvs in psett.Where(x => x.PuntoVendita.ID == item.ID))
                {
                    item.Settori.AddRange(settori.Where(s=> s.ID == pvs.Settore.ID).ToList());
                }
            }
            return punti.OrderBy(x=> x.Insegna).ToList();
        }
        public List<Nominativo> GetNominativi()
        {
            return conn.GetDataTable("SELECT * FROM ANAGRAFICHE.NOMINATIVI WHERE ANNULLATO=0 ORDER BY COGNOME, NOME").TransformToList<Nominativo>();
        }

        public List<Nominativo> GetNominativoGenerico()
        {
            bool manca = false;
            
            List<SqlParameter> lp = new List<SqlParameter>();
            DataTable dt = conn.GetDataTable("SELECT * FROM ANAGRAFICHE.NOMINATIVI WHERE ID = 1 ", lp);
            if (manca) return null;

            if (dt.Rows.Count == 0)
            {
                manca = true;
                string sql = " set identity_insert Anagrafiche.Nominativi on;";
                sql += " Insert into Anagrafiche.Nominativi(ID, COGNOME, NOME) values(1, 'Cliente', 'Generico');";
                sql += " set identity_insert Anagrafiche.Nominativi off;";
                conn.ExecuteSql(sql);
                return GetNominativoGenerico();
            }

            return dt.TransformToList<Nominativo>();
        }


        public List<Nominativo> GetNominativi(string nominativo)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ricerca", nominativo));
            DataTable dt = conn.GetDataTable("SELECT * FROM ANAGRAFICHE.NOMINATIVI WHERE ANNULLATO=0 AND (COGNOME + ' ' + NOME LIKE @RICERCA + '%') ORDER BY COGNOME, NOME", lp);
            return dt.TransformToList<Nominativo>();
        }

        public Nominativo GetNominativoByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("EMAIL", email.Trim()));
            DataTable dt = conn.GetDataTable(
                "SELECT TOP 1 * FROM ANAGRAFICHE.NOMINATIVI WHERE ANNULLATO=0 AND LTRIM(RTRIM(EMAIL1)) = @EMAIL",
                lp);
            if (dt.Rows.Count == 0) return null;
            List<Nominativo> lst = dt.TransformToList<Nominativo>();
            return lst.Count > 0 ? lst[0] : null;
        }
        public List<AbbinamentoPostoConvenzione> GetAbbinamentiConvenzione(Convenzione convenzione)
        {
            string st = "SELECT * FROM ANAGRAFICHE.PostiAbbinatiConvenzione WHERE IDCONVENZIONE = @IDCONVENZIONE;";
//            st += "SELECT P.* FROM Mappa.Posti P JOIN ANAGRAFICHE.PostiAbbinatiConvenzione PAC ON P.IDSETTORE=PAC.IDSETTORE AND P.RIGA=PAC.RIGA AND P.COLONNA=PAC.COLONNA WHERE PAC.IDCONVENZIONE=@IDCONVENZIONE)";
            
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("IDCONVENZIONE", convenzione.ID));
            DataSet ds = conn.GetDataset(st,lp);
            List<AbbinamentoPostoConvenzione> abbinamenti = ds.Tables[0].TransformToList<AbbinamentoPostoConvenzione>();
            return abbinamenti;
        }
        public List<AbbinamentoPostoConvenzione> GetAbbinamentiSettore(Settore settore)
        {
            string st = "SELECT PAC.*, P.INSEGNA, P.INSEGNA2 FROM ANAGRAFICHE.PostiAbbinatiConvenzione PAC JOIN MAPPA.POSTI P ON PAC.IDSETTORE = P.IDSETTORE AND PAC.RIGA=P.RIGA AND PAC.COLONNA=P.COLONNA WHERE PAC.IDSETTORE = @IDSETTORE;";
            st += "SELECT * FROM ANAGRAFICHE.CONVENZIONI;";

            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("IDSETTORE", settore.ID));
            DataSet ds = conn.GetDataset(st, lp);

            
            List<AbbinamentoPostoConvenzione> abbinamenti = ds.Tables[0].TransformToList<AbbinamentoPostoConvenzione>();
            List<Convenzione> convenzioni = ds.Tables[1].TransformToList<Convenzione>();

            foreach (AbbinamentoPostoConvenzione item in abbinamenti)
            {
                item.Convenzione = convenzioni.Find(x => x.ID == item.Convenzione.ID);
            }

            return abbinamenti;
        }
        public void CreateTable<T>()
        {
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
                if (typeof(T).Equals(typeof(Convenzione)))
                {
                    return Delete(record as Convenzione);
                }
                if (typeof(T).Equals(typeof(Nominativo)))
                {
                    return Delete(record as Nominativo);
                }
                if (typeof(T).Equals(typeof(Operatore)))
                {
                    return Delete(record as Operatore);
                }
                if (typeof(T).Equals(typeof(Bagnino)))
                {
                    return Delete(record as Bagnino);
                }
                if (typeof(T).Equals(typeof(PuntoVendita)))
                {
                    return Delete(record as PuntoVendita);
                }
                if (typeof(T).Equals(typeof(OperatorePuntoVendita)))
                {
                    return Delete(record as OperatorePuntoVendita);
                }
                if (typeof(T).Equals(typeof(AbbinamentoPostoConvenzione)))
                {
                    return Delete(record as AbbinamentoPostoConvenzione);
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
                if (typeof(T).Equals(typeof(Convenzione)))
                {
                    return Exist(record as Convenzione);
                }
                if (typeof(T).Equals(typeof(Nominativo)))
                {
                    return Exist(record as Nominativo);
                }
                if (typeof(T).Equals(typeof(Operatore)))
                {
                    return Exist(record as Operatore);
                }
                if (typeof(T).Equals(typeof(Bagnino)))
                {
                    return Exist(record as Bagnino);
                }
                if (typeof(T).Equals(typeof(PuntoVendita)))
                {
                    return Exist(record as PuntoVendita);
                }
                if (typeof(T).Equals(typeof(OperatorePuntoVendita)))
                {
                    return Exist(record as OperatorePuntoVendita);
                }
                if (typeof(T).Equals(typeof(AbbinamentoPostoConvenzione)))
                {
                    return Exist(record as AbbinamentoPostoConvenzione);
                }
            }
            catch (Exception)
            {
                throw;
            }
            return false;
        }
        public bool Insert<T>(T record)
        {
            try
            {

                if (typeof(T).Equals(typeof(Convenzione)))
                {
                    return Insert(record as Convenzione);
                }
                if (typeof(T).Equals(typeof(Nominativo)))
                {
                    return Insert(record as Nominativo);
                }
                if (typeof(T).Equals(typeof(Operatore)))
                {
                    return Insert(record as Operatore);
                }
                if (typeof(T).Equals(typeof(Bagnino)))
                {
                    return Insert(record as Bagnino);
                }
                if (typeof(T).Equals(typeof(PuntoVendita)))
                {
                    return Insert(record as PuntoVendita);
                }
                if (typeof(T).Equals(typeof(OperatorePuntoVendita)))
                {
                    return Insert(record as OperatorePuntoVendita);
                }
                if (typeof(T).Equals(typeof(AbbinamentoPostoConvenzione)))
                {
                    return Insert(record as AbbinamentoPostoConvenzione);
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
                if (typeof(T).Equals(typeof(Convenzione)))
                {
                    return Update(record as Convenzione);
                }
                if (typeof(T).Equals(typeof(Nominativo)))
                {
                    return Update(record as Nominativo);
                }
                if (typeof(T).Equals(typeof(Operatore)))
                {
                    return Update(record as Operatore);
                }
                if (typeof(T).Equals(typeof(Bagnino)))
                {
                    return Update(record as Bagnino);
                }
                if (typeof(T).Equals(typeof(PuntoVendita)))
                {
                    return Update(record as PuntoVendita);
                }
                if (typeof(T).Equals(typeof(OperatorePuntoVendita)))
                {
                    return Update(record as OperatorePuntoVendita);
                }
                if (typeof(T).Equals(typeof(AbbinamentoPostoConvenzione)))
                {
                    return Update(record as AbbinamentoPostoConvenzione);
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #region Exists

        private bool Exist(Convenzione record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Anagrafiche.Convenzioni WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Nominativo record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Anagrafiche.Nominativi WHERE ID <> 0 AND ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Operatore record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Anagrafiche.Operatori WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Bagnino record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Anagrafiche.Bagnini WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(PuntoVendita record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Anagrafiche.PuntiVendita WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(OperatorePuntoVendita record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("IDP", record.PuntoVendita.ID));
            lp.Add(new SqlParameter("IDO", record.Operatore.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Anagrafiche.OperatoriPuntoVendita WHERE IDPUNTOVENDITA=@IDP AND IDOPERATORE=@IDO", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(AbbinamentoPostoConvenzione record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Anagrafiche.PostiAbbinatiConvenzione WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        #endregion

        #region Delete

        private bool Delete(Convenzione record)
        {
            try
            {
                string st = "UPDATE Anagrafiche.Convenzioni  SET ANNULLATO = 1 WHERE ID = @ID";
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
        private bool Delete(Nominativo record)
        {
            try
            {
                string st = "UPDATE Anagrafiche.Nominativi  SET ANNULLATO = 1 WHERE ID = @ID";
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
        private bool Delete(Operatore record)
        {
            try
            {
                string st = "UPDATE Anagrafiche.Operatori  SET ANNULLATO = 1 WHERE ID = @ID";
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
        private bool Delete(Bagnino record)
        {
            try
            {
                string st = "UPDATE Anagrafiche.Bagnini SET ANNULLATO = 1 WHERE ID = @ID";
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
        private bool Delete(PuntoVendita record)
        {
            try
            {
                string st = "UPDATE Anagrafiche.PuntiVendita SET ANNULLATO = 1 WHERE ID = @ID";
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
        private bool Delete(OperatorePuntoVendita record)
        {
            try
            {
                string st = "DELETE FROM Anagrafiche.OperatoriPuntoVendita WHERE IDPUNTOVENDITA=@IDP AND IDOPERATORE=@IDO";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDP", record.PuntoVendita.ID));
                lp.Add(new SqlParameter("IDO", record.Operatore.ID));
                conn.ExecuteSql(st, lp);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private bool Delete(AbbinamentoPostoConvenzione record)
        {
            try
            {
                string st = "DELETE FROM Anagrafiche.PostiAbbinatiConvenzione WHERE ID=@ID";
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
        #endregion

        #region Update
        private bool Update(Convenzione record)
        {
            try
            {
                string st = "";
                st += " UPDATE [Anagrafiche].[Convenzioni] ";
                st += " SET [INSEGNA] =  @INSEGNA ";
                st += " ,[COLORE] =      @COLORE";
                st += " ,[USERNAME] =    @USERNAME";
                st += " ,[PASSWORD] =    @PASSWORD";
                st += " ,[RAGSOC1] =     @RAGSOC1";
                st += " ,[RAGSOC2] =     @RAGSOC2";
                st += " ,[INDIRIZZO] =   @INDIRIZZO";
                st += " ,[CAP] =         @CAP";
                st += " ,[LOCALITA] =    @LOCALITA";
                st += " ,[PROVINCIA] =   @PROVINCIA";
                st += " ,[STATO] =       @STATO";
                st += " ,[CODICEFISCALE] = @CODICEFISCALE";
                st += " ,[PARTITAIVA] =  @PARTITAIVA";
                st += " ,[CELLULARE] =   @CELLULARE";
                st += " ,[TELEFONO] =    @TELEFONO";
                st += " ,[FAX] =         @FAX";
                st += " ,[EMAIL1] =       @EMAIL1";
                st += " ,[EMAIL2] =       @EMAIL2";
                st += " WHERE ID =       @ID";

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("INSEGNA", record.Insegna));
                lp.Add(new SqlParameter("COLORE", record.Colore.ToArgb()));
                lp.Add(new SqlParameter("USERNAME", record.UserName));
                lp.Add(new SqlParameter("PASSWORD", record.Password));
                lp.Add(new SqlParameter("RAGSOC1", record.RagSoc1));
                lp.Add(new SqlParameter("RAGSOC2", record.RagSoc2));
                lp.Add(new SqlParameter("INDIRIZZO", record.Indirizzo));
                lp.Add(new SqlParameter("CAP", record.Cap));
                lp.Add(new SqlParameter("LOCALITA", record.Localita));
                lp.Add(new SqlParameter("PROVINCIA", record.Provincia));
                lp.Add(new SqlParameter("STATO", record.Stato));
                lp.Add(new SqlParameter("CODICEFISCALE", record.CodiceFiscale));
                lp.Add(new SqlParameter("PARTITAIVA", record.PartitaIva));
                lp.Add(new SqlParameter("CELLULARE", record.Cellulare));
                lp.Add(new SqlParameter("TELEFONO", record.Telefono));
                lp.Add(new SqlParameter("FAX", record.Fax));
                lp.Add(new SqlParameter("EMAIL1", record.Email1));
                lp.Add(new SqlParameter("EMAIL2", record.Email2));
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
        private bool Update(Nominativo record)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(record.Email1))
                {
                    Nominativo esistente = GetNominativoByEmail(record.Email1);
                    if (esistente != null && esistente.ID != record.ID)
                    {
                        throw new NominativoDuplicatoException(esistente.ID, esistente.Cognome, esistente.Nome, record.Email1.Trim());
                    }
                }

                string st = "";
                st += " UPDATE [Anagrafiche].[Nominativi] ";
                st += " SET TITOLO =             @TITOLO ";
                st += " ,[COGNOME] =             @COGNOME";
                st += " ,[NOME] =                @NOME";
                st += " ,[INDIRIZZO] =           @INDIRIZZO";
                st += " ,[CAP] =                 @CAP";
                st += " ,[LOCALITA] =            @LOCALITA";
                st += " ,[PROVINCIA] =           @PROVINCIA";
                st += " ,[STATO] =               @STATO";
                st += " ,[CODICEFISCALE] =       @CODICEFISCALE";
                st += " ,[PARTITAIVA] =          @PARTITAIVA";
                st += " ,[EMAIL1] =              @EMAIL1";
                st += " ,[EMAIL2] =              @EMAIL2";
                st += " ,[TELEFONO] =            @TELEFONO";
                st += " ,[CELLULARE] =           @CELLULARE";
                st += " ,[FAX] =                 @FAX";
                st += " ,[DATANASCITA] =         @DATANASCITA";
                st += " ,[LOCALITANASCITA] =     @LOCALITANASCITA";
                st += " ,[DATAREGISTRAZIONE] =   @DATAREGISTRAZIONE";
                st += " ,[PRIVACY] =             @PRIVACY";
                st += " ,[DATAACCETTAZIONE] =    @DATAACCETTAZIONE";

                st += " ,[DISABILE] =            @DISABILE";
                st += " ,[FORZEORDINE] =         @FORZEORDINE";
                st += " ,[DIPENDENTE] =          @DIPENDENTE";
                st += " ,[RIFDISABILE] =         @RIFDISABILE";
                st += " ,[RIFFORZEORDINE] =      @RIFFORZEORDINE";
                st += " WHERE ID =               @ID";

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("TITOLO", record.Titolo));
                lp.Add(new SqlParameter("COGNOME", record.Cognome));
                lp.Add(new SqlParameter("NOME", record.Nome));
                lp.Add(new SqlParameter("INDIRIZZO", record.Indirizzo));
                lp.Add(new SqlParameter("CAP", record.Cap));
                lp.Add(new SqlParameter("LOCALITA", record.Localita));
                lp.Add(new SqlParameter("PROVINCIA", record.Provincia));
                lp.Add(new SqlParameter("STATO", record.Stato));
                lp.Add(new SqlParameter("CODICEFISCALE", record.CodiceFiscale));
                lp.Add(new SqlParameter("PARTITAIVA", record.PartitaIva));
                lp.Add(new SqlParameter("EMAIL1", record.Email1));
                lp.Add(new SqlParameter("EMAIL2", record.Email2));
                lp.Add(new SqlParameter("TELEFONO", record.Telefono));
                lp.Add(new SqlParameter("CELLULARE", record.Cellulare));
                lp.Add(new SqlParameter("FAX", record.Fax));
                lp.Add(new SqlParameter("DATANASCITA", record.DataNascita));
                lp.Add(new SqlParameter("LOCALITANASCITA", record.LocalitaNascita));
                lp.Add(new SqlParameter("DATAREGISTRAZIONE", record.DataRegistrazione));
                lp.Add(new SqlParameter("PRIVACY", record.Privacy));
                lp.Add(new SqlParameter("DATAACCETTAZIONE", record.DataAccettazione));
                lp.Add(new SqlParameter("DISABILE", record.Disabile));
                lp.Add(new SqlParameter("FORZEORDINE", record.ForzeOrdine));
                lp.Add(new SqlParameter("DIPENDENTE", record.Dipendente));
                lp.Add(new SqlParameter("RIFDISABILE", record.RiferimentoDisabilita));
                lp.Add(new SqlParameter("RIFFORZEORDINE", record.RiferimentoForzeOrdine));
                lp.Add(new SqlParameter("ID", record.ID));
                if (conn.ExecuteSql(st, lp) == 0)
                    return false;
                Cassa.Servizi.SergioClient.SyncNominativo(record, "UPDATE", conn);
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Update(Operatore record)
        {
            try
            {
                string st = "";
                st += " UPDATE [Anagrafiche].[Operatori] ";
                st += " SET NOMINATIVO=@NOMINATIVO";
                st += " ,PASSWORD =    @PASSWORD";
                st += " ,COLORE =    @COLORE";
                st += " ,OPERATOREESTERNO =    @OPERATOREESTERNO";

                st += " WHERE ID =     @ID";

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("NOMINATIVO", record.Nominativo));
                lp.Add(new SqlParameter("PASSWORD", record.Password));
                lp.Add(new SqlParameter("COLORE", record.Colore.ToArgb()));
                lp.Add(new SqlParameter("OPERATOREESTERNO", record.OperatoreEsterno));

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
        private bool Update(Bagnino record)
        {
            try
            {
                string st = "";
                st += " UPDATE Anagrafiche.Bagnini ";
                st += " SET NOMINATIVO=@NOMINATIVO";
                st += " ,PASSWORD =    @PASSWORD";
                st += " WHERE ID =     @ID";

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("NOMINATIVO", record.Nominativo));
                lp.Add(new SqlParameter("PASSWORD", record.Password));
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
        private bool Update(PuntoVendita record)
        {
            try
            {
                string st = "";
                st += " UPDATE [Anagrafiche].[PuntiVendita] ";
                st += " SET [INSEGNA] =  @INSEGNA ";
                st += " ,[IPKUBE] =      @IPKUBE";
                st += " ,[PORTAKUBE] =   @PORTAKUBE";
                st += " ,[ORARIOMEZZAGIORNATA] =    @ORARIOMEZZAGIORNATA";
                st += " ,[INDIRIZZO] =   @INDIRIZZO";
                st += " ,[CAP] =         @CAP";
                st += " ,[LOCALITA] =    @LOCALITA";
                st += " ,[PROVINCIA] =   @PROVINCIA";
                st += " ,[STATO] =       @STATO";
                st += " ,[TELEFONO] =    @TELEFONO";
                st += " WHERE ID =       @ID";

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("INSEGNA", record.Insegna));
                lp.Add(new SqlParameter("IPKUBE", record.IpKube));
                lp.Add(new SqlParameter("PORTAKUBE", record.PortaKube));
                lp.Add(new SqlParameter("ORARIOMEZZAGIORNATA", record.OrarioMezzaGiornata));
                lp.Add(new SqlParameter("INDIRIZZO", record.Indirizzo));
                lp.Add(new SqlParameter("CAP", record.Cap));
                lp.Add(new SqlParameter("LOCALITA", record.Localita));
                lp.Add(new SqlParameter("PROVINCIA", record.Provincia));
                lp.Add(new SqlParameter("STATO", record.Stato));
                lp.Add(new SqlParameter("TELEFONO", record.Telefono));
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
        private bool Update(OperatorePuntoVendita record)
        {
            try
            {
                string st = "UPDATE Anagrafiche.OperatoriPuntoVendita SET IDOPERATORE=@IDO, IDPUNTOVENDITA=@IDP WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDO", record.Operatore.ID));
                lp.Add(new SqlParameter("IDP", record.PuntoVendita.ID));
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
        private bool Update(AbbinamentoPostoConvenzione record)
        {
            try
            {
                string st = "";
                st += " UPDATE Anagrafiche.PostiAbbinatiConvenzione ";
                st += " SET ";
                st += " IDCONVENZIONE = @IDCONVENZIONE";
                st += " ,IDSETTORE =    @IDSETTORE";
                st += " ,RIGA =         @RIGA";
                st += " ,COLONNA =      @COLONNA";
                st += " ,DAL =          @DAL";
                st += " ,AL =           @AL";
                st += " WHERE ID =      @ID";

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDCONVENZIONE", record.Convenzione.ID));
                lp.Add(new SqlParameter("IDSETTORE", record.Posto.Settore.ID));
                lp.Add(new SqlParameter("RIGA", record.Posto.Riga));
                lp.Add(new SqlParameter("COLONNA", record.Posto.Colonna));
                lp.Add(new SqlParameter("DAL", record.Dal));
                lp.Add(new SqlParameter("AL", record.Al));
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
        #endregion

        #region Insert

        
        private bool Insert(Convenzione record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(" INSERT INTO Anagrafiche.Convenzioni ");
                sb.Append(" (INSEGNA, COLORE, USERNAME, PASSWORD, RAGSOC1, RAGSOC2, INDIRIZZO, CAP, LOCALITA, PROVINCIA, STATO, CODICEFISCALE, PARTITAIVA, CELLULARE, TELEFONO, FAX, EMAIL1, EMAIL2) ");
                sb.Append(" VALUES ");
                sb.Append(" (@INSEGNA, @COLORE, @USERNAME, @PASSWORD, @RAGSOC1, @RAGSOC2, @INDIRIZZO, @CAP, @LOCALITA, @PROVINCIA, @STATO, @CODICEFISCALE, @PARTITAIVA, @CELLULARE, @TELEFONO, @FAX, @EMAIL1, @EMAIL2); ");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("INSEGNA", record.Insegna));
                lp.Add(new SqlParameter("COLORE", record.Colore.ToArgb()));
                lp.Add(new SqlParameter("USERNAME", record.UserName));
                lp.Add(new SqlParameter("PASSWORD", record.Password));
                lp.Add(new SqlParameter("RAGSOC1", record.RagSoc1));
                lp.Add(new SqlParameter("RAGSOC2", record.RagSoc2));
                lp.Add(new SqlParameter("INDIRIZZO", record.Indirizzo));
                lp.Add(new SqlParameter("CAP", record.Cap));
                lp.Add(new SqlParameter("LOCALITA", record.Localita));
                lp.Add(new SqlParameter("PROVINCIA", record.Provincia));
                lp.Add(new SqlParameter("STATO", record.Stato));
                lp.Add(new SqlParameter("CODICEFISCALE", record.CodiceFiscale));
                lp.Add(new SqlParameter("PARTITAIVA", record.PartitaIva));
                lp.Add(new SqlParameter("CELLULARE", record.Cellulare));
                lp.Add(new SqlParameter("TELEFONO", record.Telefono));
                lp.Add(new SqlParameter("FAX", record.Fax));
                lp.Add(new SqlParameter("EMAIL1", record.Email1));
                lp.Add(new SqlParameter("EMAIL2", record.Email2));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0]; 
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(Nominativo record)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(record.Email1))
                {
                    Nominativo esistente = GetNominativoByEmail(record.Email1);
                    if (esistente != null && esistente.ID != record.ID)
                    {
                        throw new NominativoDuplicatoException(esistente.ID, esistente.Cognome, esistente.Nome, record.Email1.Trim());
                    }
                }

                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Anagrafiche.Nominativi (TITOLO, COGNOME, NOME, INDIRIZZO, CAP, LOCALITA, PROVINCIA, STATO, CODICEFISCALE, PARTITAIVA, EMAIL1, EMAIL2, TELEFONO, CELLULARE, FAX, DATANASCITA, LOCALITANASCITA, DATAREGISTRAZIONE, PRIVACY, DATAACCETTAZIONE, DISABILE, FORZEORDINE,DIPENDENTE,RIFDISABILE,RIFFORZEORDINE ) VALUES (@TITOLO, @COGNOME, @NOME, @INDIRIZZO, @CAP, @LOCALITA, @PROVINCIA, @STATO, @CODICEFISCALE, @PARTITAIVA, @EMAIL1, @EMAIL2, @TELEFONO, @CELLULARE, @FAX, @DATANASCITA, @LOCALITANASCITA, @DATAREGISTRAZIONE, @PRIVACY, @DATAACCETTAZIONE,@DISABILE, @FORZEORDINE,@DIPENDENTE,@RIFDISABILE,@RIFFORZEORDINE);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("TITOLO", record.Titolo));
                lp.Add(new SqlParameter("COGNOME", record.Cognome));
                lp.Add(new SqlParameter("NOME", record.Nome));
                lp.Add(new SqlParameter("INDIRIZZO", record.Indirizzo));
                lp.Add(new SqlParameter("CAP", record.Cap));
                lp.Add(new SqlParameter("LOCALITA", record.Localita));
                lp.Add(new SqlParameter("PROVINCIA", record.Provincia));
                lp.Add(new SqlParameter("STATO", record.Stato));
                lp.Add(new SqlParameter("CODICEFISCALE", record.CodiceFiscale));
                lp.Add(new SqlParameter("PARTITAIVA", record.PartitaIva));
                lp.Add(new SqlParameter("EMAIL1", record.Email1));
                lp.Add(new SqlParameter("EMAIL2", record.Email2));
                lp.Add(new SqlParameter("TELEFONO", record.Telefono));
                lp.Add(new SqlParameter("CELLULARE", record.Cellulare));
                lp.Add(new SqlParameter("FAX", record.Fax));
                lp.Add(new SqlParameter("DATANASCITA", record.DataNascita));
                lp.Add(new SqlParameter("LOCALITANASCITA", record.LocalitaNascita));
                lp.Add(new SqlParameter("DATAREGISTRAZIONE", record.DataRegistrazione));
                lp.Add(new SqlParameter("PRIVACY", record.Privacy));
                lp.Add(new SqlParameter("DATAACCETTAZIONE", record.DataAccettazione));
                lp.Add(new SqlParameter("DISABILE", record.Disabile));
                lp.Add(new SqlParameter("FORZEORDINE", record.ForzeOrdine));
                lp.Add(new SqlParameter("DIPENDENTE", record.Dipendente));
                lp.Add(new SqlParameter("RIFDISABILE", record.RiferimentoDisabilita));
                lp.Add(new SqlParameter("RIFFORZEORDINE", record.RiferimentoForzeOrdine));

                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                Cassa.Servizi.SergioClient.SyncNominativo(record, "INSERT", conn);
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(Operatore record)
        {
            try
            {

                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Anagrafiche.Operatori (NOMINATIVO, PASSWORD, COLORE, OPERATOREESTERNO) VALUES (@NOMINATIVO, @PASSWORD, @COLORE, @OPERATOREESTERNO);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("NOMINATIVO", record.Nominativo));
                lp.Add(new SqlParameter("PASSWORD", record.Password));
                lp.Add(new SqlParameter("COLORE", record.Colore.ToArgb()));
                lp.Add(new SqlParameter("OPERATOREESTERNO", record.OperatoreEsterno));

                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(Bagnino record)
        {
            try
            {

                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Anagrafiche.Bagnini (NOMINATIVO, PASSWORD) VALUES (@NOMINATIVO, @PASSWORD);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("NOMINATIVO", record.Nominativo));
                lp.Add(new SqlParameter("PASSWORD", record.Password));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(PuntoVendita record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Anagrafiche.PuntiVendita (INSEGNA, IPKUBE, PORTAKUBE, ORARIOMEZZAGIORNATA, INDIRIZZO, CAP, LOCALITA, PROVINCIA, STATO, TELEFONO) VALUES (@INSEGNA, @IPKUBE, @ORARIOMEZZAGIORNATA, @INDIRIZZO, @CAP, @LOCALITA, @PROVINCIA, @STATO, @TELEFONO);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("INSEGNA", record.Insegna));
                lp.Add(new SqlParameter("IPKUBE", record.IpKube));
                lp.Add(new SqlParameter("PORTAKUBE", record.PortaKube));
                lp.Add(new SqlParameter("ORARIOMEZZAGIORNATA", record.OrarioMezzaGiornata));
                lp.Add(new SqlParameter("INDIRIZZO", record.Indirizzo));
                lp.Add(new SqlParameter("CAP", record.Cap));
                lp.Add(new SqlParameter("LOCALITA", record.Localita));
                lp.Add(new SqlParameter("PROVINCIA", record.Provincia));
                lp.Add(new SqlParameter("STATO", record.Stato));
                lp.Add(new SqlParameter("TELEFONO", record.Telefono));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0]; 
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(OperatorePuntoVendita record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Anagrafiche.OperatoriPuntoVendita (IDOPERATORE, IDPUNTOVENDITA) VALUES (@IDO, @IDP);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDO", record.Operatore.ID));
                lp.Add(new SqlParameter("IDP", record.PuntoVendita.ID));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(AbbinamentoPostoConvenzione record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Anagrafiche.PostiAbbinatiConvenzione (IDCONVENZIONE, IDSETTORE, RIGA, COLONNA, DAL, AL) VALUES (@IDCONVENZIONE, @IDSETTORE, @RIGA, @COLONNA, @DAL, @AL);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDCONVENZIONE", record.Convenzione.ID));
                lp.Add(new SqlParameter("IDSETTORE", record.Posto.Settore.ID));
                lp.Add(new SqlParameter("RIGA", record.Posto.Riga));
                lp.Add(new SqlParameter("COLONNA", record.Posto.Colonna));
                lp.Add(new SqlParameter("DAL", record.Dal));
                lp.Add(new SqlParameter("AL", record.Al));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
