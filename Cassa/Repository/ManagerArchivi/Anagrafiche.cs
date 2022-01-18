using System.Data;
using System.Data.SqlClient;
using System.Text;
using Repository.Anagrafiche;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Repository.ManagerArchivi
{
    public class Anagrafiche: IArchivi
    {
        private readonly ClasseDatiIstes.ConnessioneSql conn = ClasseDatiIstes.ConnessioneSql.Instance();

        public Anagrafiche()
        {
            conn.Database = Properties.Settings.Default.DatabaseSql;
            conn.Server = Properties.Settings.Default.ServerSql;
            conn.UserName = Properties.Settings.Default.UsernameSql;
            conn.Password = Properties.Settings.Default.PasswordSql;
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
                if (typeof(T).Equals(typeof(PuntoVendita)))
                {
                    return Delete(record as PuntoVendita);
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
                if (typeof(T).Equals(typeof(PuntoVendita)))
                {
                    return Exist(record as PuntoVendita);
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
                if (typeof(T).Equals(typeof(PuntoVendita)))
                {
                    return Insert(record as PuntoVendita);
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
                if (typeof(T).Equals(typeof(PuntoVendita)))
                {
                    return Update(record as PuntoVendita);
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }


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
            DataTable dt = conn.GetDataTable("SELECT * FROM Anagrafiche.Nominativi WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Operatore record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Anagrafiche.Operatori WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(PuntoVendita record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Anagrafiche.PuntiVendita WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }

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

        private bool Update(Convenzione record)
        {
            try
            {
                string st = "";
                st += "UPDATE [Anagrafiche].[Convenzioni] ";
                st += "SET [INSEGNA] =  @INSEGNA ";
                st += ",[COLORE] =      @COLORE";
                st += ",[USERNAME] =    @USERNAME";
                st += ",[PASSWORD] =    @PASSWORD";
                st += ",[RAGSOC1] =     @RAGSOC1";
                st += ",[RAGSOC2] =     @RAGSOC2";
                st += ",[INDIRIZZO] =   @INDIRIZZO";
                st += ",[CAP] =         @CAP";
                st += ",[LOCALITA] =    @LOCALITA";
                st += ",[PROVINCIA] =   @PROVINCIA";
                st += ",[STATO] =       @STATO";
                st += ",[CODICEFISCALE] = @CODICEFISCALE";
                st += ",[PARTITAIVA] =  @PARTITAIVA";
                st += ",[CELLULARE] =   @CELLULARE";
                st += ",[TELEFONO] =    @TELEFONO";
                st += ",[FAX] =         @FAX";
                st += ",[EMAIL1] =       @EMAIL1";
                st += ",[EMAIL2] =       @EMAIL2";
                st += "WHERE ID =       @ID";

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
                string st = "";
                st += "UPDATE [Anagrafiche].[Nominativi] ";
                st += "SET TITOLO =             @TITOLO ";
                st += ",[COGNOME] =             @COGNOME";
                st += ",[NOME] =                @NOME";
                st += ",[INDIRIZZO] =           @INDIRIZZO";
                st += ",[CAP] =                 @CAP";
                st += ",[LOCALITA] =            @LOCALITA";
                st += ",[PROVINCIA] =           @PROVINCIA";
                st += ",[STATO] =               @STATO";
                st += ",[CODICEFISCALE] =       @CODICEFISCALE";
                st += ",[PARTITAIVA] =          @PARTITAIVA";
                st += ",[EMAIL1] =              @EMAIL1";
                st += ",[EMAIL2] =              @EMAIL2";
                st += ",[TELEFONO] =            @TELEFONO";
                st += ",[CELLULARE] =           @CELLULARE";
                st += ",[FAX] =                 @FAX";
                st += ",[DATANASCITA] =         @DATANASCITA";
                st += ",[DATAREGISTRAZIONE] =   @DATAREGISTRAZIONE";
                st += ",[PRIVACY] =             @PRIVACY";
                st += ",[DATAACCETTAZIONE] =    @DATAACCETTAZIONE";
                st += "WHERE ID =               @ID";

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
                lp.Add(new SqlParameter("DATAREGISTRAZIONE", record.DataRegistrazione));
                lp.Add(new SqlParameter("PRIVACY", record.Privacy));
                lp.Add(new SqlParameter("DATAACCETTAZIONE", record.DataAccettazione));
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
        private bool Update(Operatore record)
        {
            try
            {
                string st = "";
                st += " UPDATE [Anagrafiche].[Operatori] ";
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
                st += "UPDATE [Anagrafiche].[PuntiVendita] ";
                st += "SET [INSEGNA] =  @INSEGNA ";
                st += ",[IPKUBE] =      @IPKUBE";
                st += ",[ORARIOMEZZAGIORNATA] =    @ORARIOMEZZAGIORNATA";
                st += ",[INDIRIZZO] =   @INDIRIZZO";
                st += ",[CAP] =         @CAP";
                st += ",[LOCALITA] =    @LOCALITA";
                st += ",[PROVINCIA] =   @PROVINCIA";
                st += ",[STATO] =       @STATO";
                st += ",[TELEFONO] =    @TELEFONO";
                st += "WHERE ID =       @ID";

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("INSEGNA", record.Insegna));
                lp.Add(new SqlParameter("IPKUBE", record.IpKube));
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
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Anagrafiche.Nominativi (TITOLO, COGNOME, NOME, INDIRIZZO, CAP, LOCALITA, PROVINCIA, STATO, CODICEFISCALE, PARTITAIVA, EMAIL1, EMAIL2, TELEFONO, CELLULARE, FAX, DATANASCITA, DATAREGISTRAZIONE, PRIVACY, DATAACCETTAZIONE) VALUES (@TITOLO, @COGNOME, @NOME, @INDIRIZZO, @CAP, @LOCALITA, @PROVINCIA, @STATO, @CODICEFISCALE, @PARTITAIVA, @EMAIL1, @EMAIL2, @TELEFONO, @CELLULARE, @FAX, @DATANASCITA, @DATAREGISTRAZIONE, @PRIVACY, @DATAACCETTAZIONE);");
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
                lp.Add(new SqlParameter("DATAREGISTRAZIONE", record.DataRegistrazione));
                lp.Add(new SqlParameter("PRIVACY", record.Privacy));
                lp.Add(new SqlParameter("DATAACCETTAZIONE", record.DataAccettazione));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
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
                sb.Append("INSERT INTO Anagrafiche.Operatori (NOMINATIVO, PASSWORD) VALUES (@NOMINATIVO, @PASSWORD);");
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
                sb.Append("INSERT INTO Anagrafiche.PuntiVendita (INSEGNA, IPKUBE, ORARIOMEZZAGIORNATA, INDIRIZZO, CAP, LOCALITA, PROVINCIA, STATO, TELEFONO) VALUES (@INSEGNA, @IPKUBE, @ORARIOMEZZAGIORNATA, @INDIRIZZO, @CAP, @LOCALITA, @PROVINCIA, @STATO, @TELEFONO);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("INSEGNA", record.Insegna));
                lp.Add(new SqlParameter("IPKUBE", record.IpKube));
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

    }
}
