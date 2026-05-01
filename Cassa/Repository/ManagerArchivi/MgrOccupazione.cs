using System.Data;
using System.Data.SqlClient;
using Repository.Anagrafiche;
using Repository.Incassi;
using Repository.Listini;
using Repository.Mappa;
using Repository.Occupazione;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Repository.Pacchetti;

namespace Repository.ManagerArchivi
{
    public class MgrOccupazione:IArchivi
    {
        private readonly Crud.ConnessioneSql conn;

        public int IDOperatore;

        public MgrOccupazione(string server, string database, string username, string password)
        {
            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder();
            sb.DataSource = server; sb.InitialCatalog = database; sb.UserID = username; sb.Password = password;
            conn = new Crud.ConnessioneSql(sb.ConnectionString);
            
        }

        public List<TipoVoceDettaglioContratto> GetTipoVoceVendita()
        {
            return conn.GetDataTable("SELECT * FROM INCASSI.TIPOINCASSO ORDER BY ID").TransformToList<TipoVoceDettaglioContratto>();
        
        }
        public List<CanaleDiVendita> GetCanaliVendita()
        {
            return conn.GetDataTable("SELECT * FROM OCCUPAZIONE.CANALEVENDITA ORDER BY ID").TransformToList<CanaleDiVendita>();

        }

        public bool GeneraOverBooking(DettaglioVendita dv)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("IDPACCHETTO", dv.Pacchetto.ID));
            lp.Add(new SqlParameter("DAL", dv.Dal.Date));
            lp.Add(new SqlParameter("AL", dv.Al.Date));
            lp.Add(new SqlParameter("IDSETTORE", dv.Settore.ID));
            lp.Add(new SqlParameter("RIGA", dv.Riga));
            lp.Add(new SqlParameter("COLONNA", dv.Colonna));
            var a = conn.GetReturnValueFromStoredInt("GeneraOverBooking", lp);
            if (a == 0) return false;
            return true;
        }

        public DataTable GeneraOverBookingElenco(DettaglioVendita dv)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("DAL", dv.Dal.Date));
            lp.Add(new SqlParameter("AL", dv.Al.Date));
            lp.Add(new SqlParameter("IDSETTORE", dv.Settore.ID));
            lp.Add(new SqlParameter("RIGA", dv.Riga));
            lp.Add(new SqlParameter("COLONNA", dv.Colonna));
            return  conn.GetDatasetFromStored("GeneraOverBookingElenco", lp).Tables[0];
        }

        public bool GeneraOverBooking(DettaglioVendita dv, Vendita venditaesclusadalcontrollo)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("IDPACCHETTO", dv.Pacchetto.ID));
            lp.Add(new SqlParameter("DAL", dv.Dal.Date));
            lp.Add(new SqlParameter("AL", dv.Al.Date));
            lp.Add(new SqlParameter("IDSETTORE", dv.Settore.ID));
            lp.Add(new SqlParameter("RIGA", dv.Riga));
            lp.Add(new SqlParameter("COLONNA", dv.Colonna));
            lp.Add(new SqlParameter("IDVENDITAESCLUSA", venditaesclusadalcontrollo.ID));
            var a = conn.GetReturnValueFromStoredInt("GeneraOverBookingVenditaEsclusa", lp);
            if (a == 0) return false;
            return true;
        }

        public bool GetDispoNonOverBookingSergio(int idcliente, int idsettore, string codiceoggetto, int idopzione)
        {
            string sql = "SELECT * FROM OCCUPAZIONE.DETTAGLIVENDITA WHERE RIFINTERNET = @rifinternet AND IDSETTORE = @idsettore " +
                " and POSTO2=@codice AND ID=@IDOPZIONE";
            List<SqlParameter> listaparametri = new List<SqlParameter>
            {
                new SqlParameter("rifinternet", idcliente),
                new SqlParameter("idsettore", idsettore),
                new SqlParameter("CODICE", codiceoggetto),
                new SqlParameter("idopzione", idopzione)
            };

            if (conn.GetDataTable(sql, listaparametri).Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }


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
                if (typeof(T).Equals(typeof(CanaleDiVendita)))
                {
                    return Delete(record as CanaleDiVendita);
                }
                if (typeof(T).Equals(typeof(TipoVoceDettaglioContratto)))
                {
                    return Delete(record as TipoVoceDettaglioContratto);
                }
                if (typeof(T).Equals(typeof(Vendita)))
                {
                    return Delete(record as Vendita);
                }
                if (typeof(T).Equals(typeof(DettaglioVendita)))
                {
                    return Delete(record as DettaglioVendita);
                }
                if (typeof(T).Equals(typeof(Ospite)))
                {
                    return Delete(record as Ospite);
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
                if (typeof(T).Equals(typeof(TipoVoceDettaglioContratto)))
                {
                    return Exist(record as TipoVoceDettaglioContratto);
                }
                if (typeof(T).Equals(typeof(CanaleDiVendita)))
                {
                    return Exist(record as CanaleDiVendita);
                }
                if (typeof(T).Equals(typeof(Vendita)))
                {
                    return Exist(record as Vendita);
                }
                if (typeof(T).Equals(typeof(DettaglioVendita)))
                {
                    return Exist(record as DettaglioVendita);
                }
                if (typeof(T).Equals(typeof(Ospite)))
                {
                    return Exist(record as Ospite);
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
                if (typeof(T).Equals(typeof(Tracciabilita)))
                {
                    return Insert(record as Tracciabilita);
                }

                if (typeof(T).Equals(typeof(TipoVoceDettaglioContratto)))
                {
                    return Insert(record as TipoVoceDettaglioContratto);
                }
                if (typeof(T).Equals(typeof(CanaleDiVendita)))
                {
                    return Insert(record as CanaleDiVendita);
                }
                if (typeof(T).Equals(typeof(Vendita)))
                {
                    return Insert(record as Vendita);
                }
                if (typeof(T).Equals(typeof(DettaglioVendita)))
                {
                    return Insert(record as DettaglioVendita);
                }
                if (typeof(T).Equals(typeof(Ospite)))
                {
                    return Insert(record as Ospite);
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
                if (typeof(T).Equals(typeof(TipoVoceDettaglioContratto)))
                {
                    return Update(record as TipoVoceDettaglioContratto);
                }
                if (typeof(T).Equals(typeof(CanaleDiVendita)))
                {
                    return Update(record as CanaleDiVendita);
                }
                if (typeof(T).Equals(typeof(Vendita)))
                {
                    return Update(record as Vendita);
                }
                if (typeof(T).Equals(typeof(DettaglioVendita)))
                {
                    return Update(record as DettaglioVendita);
                }
                if (typeof(T).Equals(typeof(Ospite)))
                {
                    return Update(record as Ospite);
                }

                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private bool Exist(Ospite record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Occupazione.Ospiti WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }

        private bool Exist(CanaleDiVendita record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Occupazione.CanaleVendita WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(TipoVoceDettaglioContratto record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Occupazione.TipoVoceContratto WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Vendita record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Occupazione.Vendite WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(DettaglioVendita record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Occupazione.DettagliVendita WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }

        private bool Delete(Ospite record)
        {
            try
            {
                string st = "UPDATE Occupazione.Ospiti SET ANNULLATO=1 WHERE ID = @ID";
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
        private bool Delete(CanaleDiVendita record)
        {
            try
            {
                string st = "UPDATE Occupazione.CanaleVendita SET ANNULLATO=1 WHERE ID = @ID";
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
        private bool Delete(TipoVoceDettaglioContratto record)
        {
            try
            {
                string st = "UPDATE Occupazione.TipoVoceContratto SET ANNULLATO=1  WHERE ID = @ID";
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
        private bool Delete(Vendita record)
        {
            try
            {
                string st = "UPDATE Occupazione.Vendite SET ANNULLATO=1, DATAORAOPERAZIONEANNULLO=GETDATE() WHERE ID=@ID";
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
        private bool Delete(DettaglioVendita record)
        {
            try
            {
                string st = "UPDATE Occupazione.DettagliVendita SET ANNULLATO=1, DATAANNULLAMENTO=GETDATE() WHERE ID=@ID";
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


        private bool Update(Ospite record)
        {
            try
            {
                string st = "UPDATE Occupazione.Ospiti SET DAL=@DAL, " +
                    "AL=@AL, " + 
                    "DESCRIZIONE=@DESCRIZIONE, " +
                    "IDSETTORE=@IDSETTORE, " +
                    "RIGA=@RIGA, " + 
                    "COLONNA=@COLONNA WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DAL", record.Dal));
                lp.Add(new SqlParameter("AL", record.Al));
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("IDSETTORE", record.IDSettore));
                lp.Add(new SqlParameter("RIGA", record.Riga));
                lp.Add(new SqlParameter("COLONNA", record.Colonna));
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

        private bool Update(CanaleDiVendita record)
        {
            try
            {
                string st = "UPDATE Occupazione.CanaleVendita SET DESCRIZIONE=@DESCRIZIONE WHERE ID = @ID";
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
        private bool Update(TipoVoceDettaglioContratto record)
        {
            try
            {
                string st = "UPDATE Occupazione.TipoVoceContratto SET DESCRIZIONE=@DESCRIZIONE, OCCUPAPOSTO=@OCCUPAPOSTO WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("OCCUPAPOSTO", record.OccupaPosto));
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
        private bool Update(Vendita record)
        {
            try
            {
                string st = "UPDATE Occupazione.Vendite SET DA_FATTURARE=@DA_FATTURARE, ANNO=@ANNO, " +
                    "PROGRESSIVO=@PROGRESSIVO, IDTIPOVOCE=@IDTIPOVOCE, DAL=@DAL, AL=@AL, " +
                    "DATASCADENZAPREVENTIVO=@DATASCADENZAPREVENTIVO,IDPUNTOVENDITA=@IDPUNTOVENDITA, " +
                    "IDOPERATORE=@IDOPERATORE, IDNOMINATIVO=@IDNOMINATIVO, IDCONVENZIONE=@IDCONVENZIONE, " +
                    "IDCANALEDIVENDITA = @IDCANALEDIVENDITA, MEZZAGIORNATA=@MEZZAGIORNATA, STAGIONALE=@STAGIONALE, " +
                    "TARIFFARILEVATA=@TARIFFARILEVATA, IDLISTINO=@IDLISTINO, PERCSCONTO=@PERCSCONTO, " +
                    "SCONTO=@SCONTO, IDIVA=@IDIVA, ANNOTAZIONI=@ANNOTAZIONI, PROVVISORIA=@PROVVISORIA, " +
                    "DATAPROVVISORIA=@DATAPROVVISORIA,DATAORAOPERAZIONEANNULLO=@DATAORAOPERAZIONEANNULLO, " +
                    "CHIUSA=@CHIUSA,DATACHIUSURA=@DATACHIUSURA,IDOPERATORECHIUSURA=@IDOPERATORECHIUSURA," +
                    "DATAORAOPERAZIONECHIUSURA=@DATAORAOPERAZIONECHIUSURA, IDOPERATORESTORNO=@IDOPERATORESTORNO," +
                    "STORNATA=@STORNATA,DATAORAOPERAZIONESTORNO=@DATAORAOPERAZIONESTORNO, " +
                    "TEMPORANEA_INTERNET=@TEMPORANEA_INTERNET, " +
                    "VOUCHER=@VOUCHER, " +
                    "IMPORTOCAUZIONE=@IMPORTOCAUZIONE, " +
                    "DATAORACAUZIONE=@DATAORACAUZIONE, " +
                    "IDOPERATORECAUZIONE=@IDOPERATORECAUZIONE, " +
                    "DATAORARESOCAUZIONE=@DATAORARESOCAUZIONE, " +
                    "IDOPERATORERESOCAUZIONE=@IDOPERATORERESOCAUZIONE " +
                    "WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DA_FATTURARE", record.Da_Fatturare));
                lp.Add(new SqlParameter("ANNO", record.Anno));
                lp.Add(new SqlParameter("PROGRESSIVO", record.ProgressivoAnno));

                lp.Add(new SqlParameter("IDTIPOVOCE", record.TipoVoce.ID));
                lp.Add(new SqlParameter("DAL", record.Dal));
                lp.Add(new SqlParameter("AL", record.Al));
                lp.Add(new SqlParameter("DATASCADENZAPREVENTIVO", record.DataScadenzaPreventivo));
                //lp.Add(new SqlParameter("QTA", record.Qta));
                lp.Add(new SqlParameter("IDPUNTOVENDITA", record.PuntoVendita.ID));
                lp.Add(new SqlParameter("IDOPERATORE", record.OperatoreCassa.ID));
                lp.Add(new SqlParameter("IDNOMINATIVO", record.NominativoCliente.ID));
                lp.Add(new SqlParameter("IDCONVENZIONE", record.ConvenzioneOperatoreTuristico.ID));
                lp.Add(new SqlParameter("IDCANALEDIVENDITA", record.CanalediVendita.ID));
                lp.Add(new SqlParameter("MEZZAGIORNATA", record.MezzaGiornata));
                lp.Add(new SqlParameter("STAGIONALE", record.Stagionale));
                lp.Add(new SqlParameter("TARIFFARILEVATA", record.TariffaRilevata));
                lp.Add(new SqlParameter("IDLISTINO", record.IDListino));
                lp.Add(new SqlParameter("PERCSCONTO", record.PercSconto));
                lp.Add(new SqlParameter("SCONTO", record.Sconto));
                lp.Add(new SqlParameter("IDIVA", record.AliquotaIva.ID));
                lp.Add(new SqlParameter("ANNOTAZIONI", record.Annotazioni));
                lp.Add(new SqlParameter("PROVVISORIA", record.Provvisoria));
                lp.Add(new SqlParameter("DATAPROVVISORIA", DateTime.Now));

                lp.Add(new SqlParameter("DATAORAOPERAZIONEANNULLO", record.DataOraOperazioneAnnullo));
                
                lp.Add(new SqlParameter("CHIUSA", record.Chiusa));
                lp.Add(new SqlParameter("DATACHIUSURA", record.DataChiusura));
                lp.Add(new SqlParameter("IDOPERATORECHIUSURA", record.OperatoreChiusura.ID));
                lp.Add(new SqlParameter("DATAORAOPERAZIONECHIUSURA", record.DataOraOperazioneChiusura));

                lp.Add(new SqlParameter("STORNATA", record.Stornata)); 
                lp.Add(new SqlParameter("IDOPERATORESTORNO", record.OperatoreStorno.ID));
                lp.Add(new SqlParameter("DATAORAOPERAZIONESTORNO", record.DataOraOperazioneStorno));

                lp.Add(new SqlParameter("TEMPORANEA_INTERNET", record.TemporaneaInternet));
                lp.Add(new SqlParameter("VOUCHER", record.Voucher));

                lp.Add(new SqlParameter("IMPORTOCAUZIONE", record.ImportoCauzione));
                lp.Add(new SqlParameter("DATAORACAUZIONE", record.DataOraCauzione.Year < 1900 ? (object)DBNull.Value : record.DataOraCauzione));
                lp.Add(new SqlParameter("IDOPERATORECAUZIONE", record.OperatoreCauzione == null || record.OperatoreCauzione.ID == 0 ? (object)DBNull.Value : record.OperatoreCauzione.ID));
                lp.Add(new SqlParameter("DATAORARESOCAUZIONE", record.DataOraResoCauzione.Year < 1900 ? (object)DBNull.Value : record.DataOraResoCauzione));
                lp.Add(new SqlParameter("IDOPERATORERESOCAUZIONE", record.OperatoreResoCauzione == null || record.OperatoreResoCauzione.ID == 0 ? (object)DBNull.Value : record.OperatoreResoCauzione.ID));

                lp.Add(new SqlParameter("ID", record.ID));
                if (conn.ExecuteSql(st, lp) == 0)
                    return false;

                conn.GetReturnValueFromStoredInt("AGGIORNATESTORICERCA", new List<SqlParameter>() { new SqlParameter("IDVENDITA", record.ID) });

                return true;
            }
            catch (Exception)
            {
                throw;

            }
        }
        private bool Update(DettaglioVendita record)
        {
            try
            {
                string st = "UPDATE Occupazione.DettagliVendita SET RIFINTERNET=@RIFINTERNET, IDVENDITA=@IDVENDITA, ";
                st += " IDPACCHETTO=@IDPACCHETTO, DAL=@DAL, AL=@AL, IDSETTORE=@IDSETTORE, ";
                st += " IDOPERATORE=@IDOPERATORE, ";
                st += " IMPORTO=@IMPORTO, LOCK_IMPORTO=@LOCK_IMPORTO, IMPORTOSCONTO=@IMPORTOSCONTO, PERCSCONTO=@PERCSCONTO, LOCK_SCONTO=@LOCK_SCONTO, IDPOSIZIONE=@IDPOSIZIONE, POSTO=@POSTO, POSTO2=@POSTO2, RIGA=@RIGA, COLONNA=@COLONNA ";
                st+=" WHERE ID = @ID";

                List<SqlParameter> lp = new List<SqlParameter>();

                lp.Add(new SqlParameter("RIFINTERNET", record.RifInternet));
                lp.Add(new SqlParameter("IDVENDITA", record.Vendita.ID));
                lp.Add(new SqlParameter("IDPACCHETTO", record.Pacchetto.ID));
                lp.Add(new SqlParameter("DAL", record.Dal));
                lp.Add(new SqlParameter("AL", record.Al));
                lp.Add(new SqlParameter("IDSETTORE", record.Settore.ID));
                lp.Add(new SqlParameter("IDOPERATORE", record.Operatore.ID));

                lp.Add(new SqlParameter("IMPORTO", record.ImportoLordo));
                lp.Add(new SqlParameter("LOCK_IMPORTO", record.ImportoLocked));
                lp.Add(new SqlParameter("IMPORTOSCONTO", record.ImportoSconto));
                lp.Add(new SqlParameter("PERCSCONTO", record.PercSconto));
                lp.Add(new SqlParameter("LOCK_SCONTO", record.ImportoScontoLocked));

                lp.Add(new SqlParameter("IDPOSIZIONE", record.Posizione.ID));
                lp.Add(new SqlParameter("POSTO", record.InsegnaPosto));
                lp.Add(new SqlParameter("POSTO2", record.InsegnaPosto2));
                lp.Add(new SqlParameter("RIGA", record.Riga));
                lp.Add(new SqlParameter("COLONNA", record.Colonna));
                lp.Add(new SqlParameter("IDPADRE", record.IDPadre));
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

        private bool Insert(Ospite record)
        {
            try
            {
                string st = "INSERT INTO Occupazione.Ospiti (DAL, AL, DESCRIZIONE, IDSETTORE, RIGA, COLONNA) " +
                    " VALUES " +
                    " (@DAL, @AL, @DESCRIZIONE, @IDSETTORE, @RIGA, @COLONNA); SELECT SCOPE_IDENTITY() AS NEWID;";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DAL", record.Dal));
                lp.Add(new SqlParameter("AL", record.Al));
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("IDSETTORE", record.IDSettore));
                lp.Add(new SqlParameter("RIGA", record.Riga));
                lp.Add(new SqlParameter("COLONNA", record.Colonna));
                record.ID = (int)(decimal)conn.GetDataTable(st.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(CanaleDiVendita record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Occupazione.CanaleVendita (DESCRIZIONE) VALUES (@DESCRIZIONE);");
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
        private bool Insert(Tracciabilita record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Occupazione.Tracciabilita (IDDettaglio, Testo) VALUES (@IDDettaglio, @Testo);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDDettaglio", record.IDDettaglio));
                lp.Add(new SqlParameter("Testo", record.Testo));
                int a = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(TipoVoceDettaglioContratto record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Occupazione.TipoVoceContratto (DESCRIZIONE, OCCUPAPOSTO) VALUES (@DESCRIZIONE, @OCCUPAPOSTO);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("OCCUPAPOSTO", record.OccupaPosto));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(Vendita record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Occupazione.Vendite (DA_FATTURARE, ANNO, PROGRESSIVO, IDTIPOVOCE, DAL, AL, DATASCADENZAPREVENTIVO,  IDPUNTOVENDITA, IDOPERATORE, IDNOMINATIVO, IDCONVENZIONE, IDCANALEDIVENDITA, MEZZAGIORNATA, STAGIONALE, TARIFFARILEVATA, IDLISTINO, PERCSCONTO, SCONTO, IDIVA, ANNOTAZIONI, DATAREGISTRAZIONE, PROVVISORIA, DATAPROVVISORIA,DATAORAOPERAZIONEANNULLO,CHIUSA,DATACHIUSURA,IDOPERATORECHIUSURA,DATAORAOPERAZIONECHIUSURA,STORNATA,IDOPERATORESTORNO,DATAORAOPERAZIONESTORNO, TEMPORANEA_INTERNET, VOUCHER, IMPORTOCAUZIONE, DATAORACAUZIONE, IDOPERATORECAUZIONE, DATAORARESOCAUZIONE, IDOPERATORERESOCAUZIONE) ");
                sb.Append(" VALUES ");
                sb.Append("(@DA_FATTURARE, @ANNO, @PROGRESSIVO, @IDTIPOVOCE, @DAL, @AL, @DATASCADENZAPREVENTIVO, @IDPUNTOVENDITA, @IDOPERATORE, @IDNOMINATIVO, @IDCONVENZIONE, @IDCANALEDIVENDITA, @MEZZAGIORNATA, @STAGIONALE, @TARIFFARILEVATA, @IDLISTINO, @PERCSCONTO, @SCONTO, @IDIVA, @ANNOTAZIONI, @DATAREGISTRAZIONE, @PROVVISORIA, @DATAPROVVISORIA, @DATAORAOPERAZIONEANNULLO, @CHIUSA, @DATACHIUSURA, @IDOPERATORECHIUSURA, @DATAORAOPERAZIONECHIUSURA,@STORNATA,@IDOPERATORESTORNO,@DATAORAOPERAZIONESTORNO, @TEMPORANEA_INTERNET, @VOUCHER, @IMPORTOCAUZIONE, @DATAORACAUZIONE, @IDOPERATORECAUZIONE, @DATAORARESOCAUZIONE, @IDOPERATORERESOCAUZIONE);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DA_FATTURARE", record.Da_Fatturare));
                lp.Add(new SqlParameter("ANNO", record.Anno));
                lp.Add(new SqlParameter("PROGRESSIVO", record.ProgressivoAnno));
                lp.Add(new SqlParameter("IDTIPOVOCE", record.TipoVoce.ID));
                lp.Add(new SqlParameter("DAL", record.Dal));
                lp.Add(new SqlParameter("AL", record.Al));
                lp.Add(new SqlParameter("DATASCADENZAPREVENTIVO", record.DataScadenzaPreventivo));
                //lp.Add(new SqlParameter("QTA", record.Qta));
                lp.Add(new SqlParameter("IDPUNTOVENDITA", record.PuntoVendita.ID));
                lp.Add(new SqlParameter("IDOPERATORE", record.OperatoreCassa.ID));
                lp.Add(new SqlParameter("IDNOMINATIVO", record.NominativoCliente.ID));
                lp.Add(new SqlParameter("IDCONVENZIONE", record.ConvenzioneOperatoreTuristico.ID));
                lp.Add(new SqlParameter("IDCANALEDIVENDITA", record.CanalediVendita.ID));
                lp.Add(new SqlParameter("MEZZAGIORNATA", record.MezzaGiornata));
                lp.Add(new SqlParameter("STAGIONALE", record.Stagionale));
                lp.Add(new SqlParameter("TARIFFARILEVATA", record.TariffaRilevata));
                lp.Add(new SqlParameter("IDLISTINO", record.IDListino));
                lp.Add(new SqlParameter("PERCSCONTO", record.PercSconto));
                lp.Add(new SqlParameter("SCONTO", record.Sconto));
                lp.Add(new SqlParameter("IDIVA", record.AliquotaIva.ID));
                lp.Add(new SqlParameter("ANNOTAZIONI", record.Annotazioni));
                lp.Add(new SqlParameter("DATAREGISTRAZIONE", DateTime.Now));
                lp.Add(new SqlParameter("PROVVISORIA", record.Provvisoria));
                lp.Add(new SqlParameter("DATAPROVVISORIA", DateTime.Now));

                lp.Add(new SqlParameter("DATAORAOPERAZIONEANNULLO", record.DataOraOperazioneAnnullo));
                lp.Add(new SqlParameter("CHIUSA", record.Chiusa));
                lp.Add(new SqlParameter("DATACHIUSURA", record.DataChiusura));
                lp.Add(new SqlParameter("IDOPERATORECHIUSURA", record.OperatoreChiusura.ID));
                lp.Add(new SqlParameter("DATAORAOPERAZIONECHIUSURA", record.DataOraOperazioneChiusura));

                lp.Add(new SqlParameter("STORNATA", record.Stornata));
                lp.Add(new SqlParameter("IDOPERATORESTORNO", record.OperatoreStorno.ID));
                lp.Add(new SqlParameter("DATAORAOPERAZIONESTORNO", record.DataOraOperazioneStorno));

                lp.Add(new SqlParameter("TEMPORANEA_INTERNET", record.TemporaneaInternet));
                lp.Add(new SqlParameter("VOUCHER", record.Voucher ?? ""));

                lp.Add(new SqlParameter("IMPORTOCAUZIONE", record.ImportoCauzione));
                lp.Add(new SqlParameter("DATAORACAUZIONE", record.DataOraCauzione.Year < 1900 ? (object)DBNull.Value : record.DataOraCauzione));
                lp.Add(new SqlParameter("IDOPERATORECAUZIONE", record.OperatoreCauzione == null || record.OperatoreCauzione.ID == 0 ? (object)DBNull.Value : record.OperatoreCauzione.ID));
                lp.Add(new SqlParameter("DATAORARESOCAUZIONE", record.DataOraResoCauzione.Year < 1900 ? (object)DBNull.Value : record.DataOraResoCauzione));
                lp.Add(new SqlParameter("IDOPERATORERESOCAUZIONE", record.OperatoreResoCauzione == null || record.OperatoreResoCauzione.ID == 0 ? (object)DBNull.Value : record.OperatoreResoCauzione.ID));

                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(DettaglioVendita record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Occupazione.DettagliVendita (RIFINTERNET, IDVENDITA,IDPACCHETTO,DAL,AL,IDSETTORE,IDPOSIZIONE,IDOPERATORE,POSTO,POSTO2,RIGA,COLONNA,IDPADRE,IMPORTO,LOCK_IMPORTO,IMPORTOSCONTO,PERCSCONTO,LOCK_SCONTO) ");
                sb.Append(" VALUES ");
                sb.Append("(@RIFINTERNET,@IDVENDITA,@IDPACCHETTO,@DAL,@AL,@IDSETTORE,@IDPOSIZIONE,@IDOPERATORE,@POSTO,@POSTO2,@RIGA,@COLONNA,@IDPADRE,@IMPORTO,@LOCK_IMPORTO,@IMPORTOSCONTO,@PERCSCONTO,@LOCK_SCONTO);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("RIFINTERNET", record.RifInternet));
                lp.Add(new SqlParameter("IDVENDITA", record.Vendita.ID));
                lp.Add(new SqlParameter("IDPACCHETTO", record.Pacchetto.ID));
                lp.Add(new SqlParameter("DAL", record.Dal));
                lp.Add(new SqlParameter("AL", record.Al));
                lp.Add(new SqlParameter("IDSETTORE", record.Settore.ID));
                lp.Add(new SqlParameter("IDPOSIZIONE", record.Posizione.ID));
                lp.Add(new SqlParameter("IDOPERATORE", record.Operatore.ID));
                lp.Add(new SqlParameter("POSTO", record.InsegnaPosto));
                lp.Add(new SqlParameter("POSTO2", record.InsegnaPosto2));
                lp.Add(new SqlParameter("RIGA", record.Riga));
                lp.Add(new SqlParameter("COLONNA", record.Colonna));
                lp.Add(new SqlParameter("IDPADRE", record.IDPadre));

                lp.Add(new SqlParameter("IMPORTO", record.ImportoLordo));
                lp.Add(new SqlParameter("LOCK_IMPORTO", record.ImportoLocked));
                lp.Add(new SqlParameter("IMPORTOSCONTO", record.ImportoSconto));
                lp.Add(new SqlParameter("PERCSCONTO", record.PercSconto));
                lp.Add(new SqlParameter("LOCK_SCONTO", record.ImportoScontoLocked));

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
