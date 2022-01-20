using System.Data;
using System.Data.SqlClient;
using Repository.Incassi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Crud;
using System.Text.RegularExpressions;
using Repository.Occupazione;

namespace Repository.ManagerArchivi
{
    public class MgrIncassi:IArchivi
    {
        private readonly Crud.ConnessioneSql conn;
        public MgrIncassi(string server, string database, string username, string password)
        {
            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder();
            sb.DataSource = server; sb.InitialCatalog = database; sb.UserID = username; sb.Password = password;
            conn = new Crud.ConnessioneSql(sb.ConnectionString);
        }

        public void SetVenditaPack(Pack pack)
        {
            string updatePack = "UPDATE INCASSI.PACKS SET VENDUTO = 1, DATAVENDITA = GETDATE() WHERE CODICE = '" + pack.Codice + "'";
            conn.ExecuteSql(updatePack);
        }
        
        public void SetImportoAZaroPerVoucher(Vendita v)
        {
            conn.ExecuteSql("UPDATE OCCUPAZIONE.DETTAGLIVENDITA SET IMPORTODALISTINO = 0, LOCK_IMPORTO=1, IMPORTO=0 WHERE IDVENDITA = " + v.ID);
        }

        public Voucher GetInfoVoucher(string codice)
        {
            if (codice == null) codice = "";

            DataTable dt = conn.GetDatasetFromStored("GetVoucherFromCode", new List<SqlParameter>() { new SqlParameter("codice",codice) }).Tables[0];

            Voucher v = new Voucher();

            if (dt.Rows.Count > 0)
            {
                v.ID = dt.Rows[0]["ID"].ValoreCampo<int>();
                v.Codice = dt.Rows[0]["Codice"].ToString();
                v.Dal = dt.Rows[0]["Dal"].ValoreCampo<DateTime>();
                v.Al = dt.Rows[0]["Al"].ValoreCampo<DateTime>();
                v.Valido = dt.Rows[0]["valido"].ValoreCampo<bool>();
            }
            else
            {
                v.ID = 0;
                v.Codice = dt.Rows[0]["Codice"].ToString();
                v.Dal = DateTime.Today;
                v.Al = DateTime.Today;
                v.Valido = false;
            }
            return v;
        }
        public Pack GetInfoPack(string codice)
        {
            if (codice == null) codice = "";

            DataTable dt = conn.GetDatasetFromStored("GetPackFromCode", new List<SqlParameter>() { new SqlParameter("codice", codice) }).Tables[0];


            if (dt.Rows.Count == 0) { return new Pack() { ID=0, Codice=codice, Costo=0, Ingressi=0, Usati=0 }; }

            Pack p = new Pack
            {
                ID = dt.Rows[0]["ID"].ValoreCampo<int>(),
                Codice = dt.Rows[0]["Codice"].ToString(),
                Costo = dt.Rows[0]["costo"].ValoreCampo<decimal>(),
                Ingressi = dt.Rows[0]["ingressi"].ValoreCampo<int>(),
                Usati = dt.Rows[0]["usati"].ValoreCampo<int>(),
                Venduto = dt.Rows[0]["venduto"].ValoreCampo<bool>(),
                DataVendita = dt.Rows[0]["datavendita"].ValoreCampo<DateTime>()

            };
            return p;
        }

        public List<ItemChiusura> GetChiusura(int IDPuntoVendita, DateTime data)
        {
            List<SqlParameter> listaparametri = new List<SqlParameter>();
            listaparametri.Add(new SqlParameter("idpuntovendita", IDPuntoVendita));
            listaparametri.Add(new SqlParameter("data", data));
            DataSet ds = conn.GetDatasetFromStored("GetChiusuraPuntoVendita", listaparametri);
            return ds.Tables[0].DataTableToList<ItemChiusura>();
        }
        public List<GroupChiusura> GetChiusura_TipoOperazione(int IDPuntoVendita, DateTime data)
        {
            List<SqlParameter> listaparametri = new List<SqlParameter>();
            listaparametri.Add(new SqlParameter("idpuntovendita", IDPuntoVendita));
            listaparametri.Add(new SqlParameter("data", data));
            DataSet ds = conn.GetDatasetFromStored("GetChiusuraPuntoVendita", listaparametri);
            return ds.Tables[1].DataTableToList<GroupChiusura>();
        }
        public List<GroupChiusura> GetChiusura_ModalitaIncasso(int IDPuntoVendita, DateTime data)
        {
            List<SqlParameter> listaparametri = new List<SqlParameter>();
            listaparametri.Add(new SqlParameter("idpuntovendita", IDPuntoVendita));
            listaparametri.Add(new SqlParameter("data", data));
            DataSet ds = conn.GetDatasetFromStored("GetChiusuraPuntoVendita", listaparametri);
            return ds.Tables[2].DataTableToList<GroupChiusura>();
        }
        
        
        /// <summary>
        /// INDICA SE LA VENDITA HA GIA' PASSATO IL PRIMO SALDO OVE RIPORTATE LE CAPARRE
        /// </summary>
        /// <param name="idvendita"></param>
        /// <returns></returns>
        public int GetNumeroSaldi(int idvendita)
        {
            string sql = "SELECT * FROM INCASSI.VociIncasso VI JOIN Incassi.TipoIncasso TI ON VI.IDTIPOVOCE=TI.ID WHERE VI.IDVENDITA=" + idvendita + " AND TI.DESCRIZIONE = 'saldo'";
            DataTable dt = conn.GetDataTable(sql);
            return dt.Rows.Count;
        }


        /// <summary>
        /// Procedura per abbinare i dettagli della vendita ancora non collegati ad uno o più pagamenti 
        /// (da adesso non si può più frazionare ma solo scegliere il tipo di pagamento)
        /// </summary>
        /// <param name="incassi"></param>
        /// <param name="v"></param>
        public void CollegaIncassiADettagli(List<Incasso> incassi, Vendita v)
        {
            // PRIMA DI TUTTO RILEVO I RECORD DEI DETTAGLI CHE NON SONO STATI AGGANCIATI A NESSUN INCASSO
            string sql = "SELECT DV.* ";
            sql += "FROM INCASSI.VoceIncasso_DettagliVendita VIDV RIGHT JOIN  Occupazione.DettagliVendita DV ON VIDV.IDDETTAGLIOVENDITA = DV.ID ";
            sql += "WHERE DV.IDVENDITA = " + v.ID + " AND VIDV.IDDETTAGLIOVENDITA IS NULL ";
            List<DettaglioVendita> listaDettagli = conn.GetDataTable(sql).TransformToList<DettaglioVendita>();
            foreach (Incasso incasso in incassi)
            {
                foreach (DettaglioVendita dettaglio in listaDettagli)
                {
                    string sqlInsert = "INSERT INTO Incassi.VoceIncasso_DettagliVendita (IDDETTAGLIOVENDITA,IDVOCEINCASSO) VALUES (@IDDETTAGLIOVENDITA,@IDVOCEINCASSO)";
                    conn.ExecuteSql(sqlInsert, new List<SqlParameter>() {
                        new SqlParameter("IDDETTAGLIOVENDITA", dettaglio.ID),
                        new SqlParameter("IDVOCEINCASSO", incasso.ID)
                    });
                }
            }
        }
        /// <summary>
        /// Ricavo l'incasso o gli incassi che interessano un particolare Dettaglio Vendita
        /// </summary>
        /// <param name="iddettaglio"></param>
        /// <returns></returns>
        public List<Incasso> GetIncassoDettaglioVendita(int iddettaglio)
        {
            try
            {
                string sql = "SELECT VI.* FROM INCASSI.VociIncasso VI JOIN Incassi.VoceIncasso_DettagliVendita VIDV ON VI.ID=VIDV.IDVOCEINCASSO WHERE VIDV.IDDETTAGLIOVENDITA=" + iddettaglio;
                return conn.GetDataTable(sql).TransformToList<Incasso>();
            }
            catch (Exception)
            {
                return new List<Incasso>();
            }
        }


        /// <summary>
        /// Ricavo i dettagli vendita interessati da un incasso
        /// </summary>
        /// <param name="idincasso"></param>
        /// <returns></returns>
        public List<DettaglioVendita> GetDettagliVenditaIncasso(int idincasso)
        {
            try
            {
                string sql = "SELECT DV.* FROM INCASSI.VoceIncasso_DettagliVendita VIDV JOIN Occupazione.DettagliVendita DV ON VIDV.IDDETTAGLIOVENDITA=DV.ID WHERE VIDV.IDVOCEINCASSO=" + idincasso.ToString();
                return conn.GetDataTable(sql).TransformToList<DettaglioVendita>();
            }
            catch (Exception)
            {
                return new List<DettaglioVendita>();
            }
        }

        public List<Buono> GetBuoni()
        {
            return conn.GetDataTable("SELECT * FROM Incassi.Buoni WHERE ANNULLATO=0 ORDER BY CODICE").TransformToList<Buono>();
        }
        public List<ModalitaIncasso> GetModalitaIncasso()
        {
            return conn.GetDataTable("SELECT * FROM Incassi.ModalitaIncasso WHERE ANNULLATO=0 ORDER BY ID").TransformToList<ModalitaIncasso>();
        }
        public List<TipoIncasso> GetTipoIncasso()
        {
            return conn.GetDataTable("SELECT * FROM Incassi.TipoIncasso WHERE ANNULLATO=0 ORDER BY ID").TransformToList<TipoIncasso>();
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
                if (typeof(T).Equals(typeof(Incasso)))
                {
                    return Delete(record as Incasso);
                }
                if (typeof(T).Equals(typeof(Buono)))
                {
                    return Delete(record as Buono);
                }
                if (typeof(T).Equals(typeof(ModalitaIncasso)))
                {
                    return Delete(record as ModalitaIncasso);
                }
                if (typeof(T).Equals(typeof(TipoIncasso)))
                {
                    return Delete(record as TipoIncasso);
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
                if (typeof(T).Equals(typeof(Incasso)))
                {
                    return Exist(record as Incasso);
                }
                if (typeof(T).Equals(typeof(Buono)))
                {
                    return Exist(record as Buono);
                }
                if (typeof(T).Equals(typeof(ModalitaIncasso)))
                {
                    return Exist(record as ModalitaIncasso);
                }
                if (typeof(T).Equals(typeof(TipoIncasso)))
                {
                    return Exist(record as TipoIncasso);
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
                if (typeof(T).Equals(typeof(Buono)))
                {
                    return Insert(record as Buono);
                }
                if (typeof(T).Equals(typeof(Incasso)))
                {
                    return Insert(record as Incasso);
                }
                if (typeof(T).Equals(typeof(ModalitaIncasso)))
                {
                    return Insert(record as ModalitaIncasso);
                }
                if (typeof(T).Equals(typeof(TipoIncasso)))
                {
                    return Insert(record as TipoIncasso);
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
                if (typeof(T).Equals(typeof(Buono)))
                {
                    return Update(record as Buono);
                }
                if (typeof(T).Equals(typeof(Incasso)))
                {
                    return Update(record as Incasso);
                }
                if (typeof(T).Equals(typeof(ModalitaIncasso)))
                {
                    return Update(record as ModalitaIncasso);
                }
                if (typeof(T).Equals(typeof(TipoIncasso)))
                {
                    return Update(record as TipoIncasso);
                }

                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private bool Exist(Buono record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Incassi.Buoni WHERE ID=@ID and id <>0", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Incasso record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Incassi.VociIncasso WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(ModalitaIncasso record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Incassi.ModalitaIncasso WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(TipoIncasso record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Incassi.TipoIncasso WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }

        private bool Delete(Buono record)
        {
            try
            {
                string st = "UPDATE Incassi.Buoni SET ANNULLATO=1 WHERE ID = @ID";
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
        private bool Delete(Incasso record)
        {
            try
            {
                string st = "UPDATE Incassi.VociIncasso SET ANNULLATO=1  WHERE ID = @ID";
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
        private bool Delete(ModalitaIncasso record)
        {
            try
            {
                string st = "UPDATE Incassi.ModalitaIncasso SET ANNULLATO=1 WHERE ID=@ID";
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
        private bool Delete(TipoIncasso record)
        {
            try
            {
                string st = "UPDATE Incassi.TipoIncasso SET ANNULLATO=1 WHERE ID=@ID";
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

        private bool Update(Buono record)
        {
            try
            {
                string st = "UPDATE Incassi.Buoni SET CODICE = @CODICE,IMPORTO = @IMPORTO,UTILIZZATO = @UTILIZZATO,DATAUTILIZZO = @DATAUTILIZZO WHERE ID=@ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("CODICE", record.Codice));
                lp.Add(new SqlParameter("IMPORTO", record.Importo));
                lp.Add(new SqlParameter("UTILIZZATO", record.Utilizzato));
                lp.Add(new SqlParameter("DATAUTILIZZO", record.DataUtilizzo));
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
        private bool Update(Incasso record)
        {
            try
            {
                string st = "UPDATE Incassi.VociIncasso SET DATA = @DATA, CODICELOTTERIA=@CODICELOTTERIA, IDVENDITA = @IDVENDITA,IDTIPOVOCE = @IDTIPOVOCE,TIPOOPERAZIONE=@TIPOOPERAZIONE,IDMODALITAINCASSO=@IDMODALITAINCASSO,IDBUONO = @IDBUONO,IDVOUCHER = @IDVOUCHER,IDPACK = @IDPACK,IDPUNTOVENDITA=@IDPUNTOVENDITA, IDSETTORE=@IDSETTORE, IMPORTO = @IMPORTO, DebitoInAperturaPratica=@DebitoInAperturaPratica, DebitoInChiusuraPratica = @DebitoInChiusuraPratica,IDOPERATORE = @IDOPERATORE, ANNOTAZIONI=@ANNOTAZIONI WHERE ID=@ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DATA", record.Data));
                lp.Add(new SqlParameter("CODICELOTTERIA", record.CodiceLotteria));
                lp.Add(new SqlParameter("IDVENDITA", record.Vendita.ID));
                lp.Add(new SqlParameter("IDTIPOVOCE", record.TipoIncasso.ID));
                lp.Add(new SqlParameter("TIPOOPERAZIONE", record.TipoOperazione));
                lp.Add(new SqlParameter("IDMODALITAINCASSO", record.ModalitaIncasso.ID));
                lp.Add(new SqlParameter("IDBUONO", record.Buono.ID));
                
                if (record.Voucher!=null)
                    lp.Add(new SqlParameter("IDVOUCHER", record.Voucher.ID));
                else
                    lp.Add(new SqlParameter("IDVOUCHER", 0));
                
                if (record.Pack != null)
                    lp.Add(new SqlParameter("IDPACK", record.Pack.ID));
                else
                    lp.Add(new SqlParameter("IDPACK", 0));

                lp.Add(new SqlParameter("IDPUNTOVENDITA", record.PuntoVendita.ID));
                lp.Add(new SqlParameter("IDSETTORE", record.Settore.ID));
                lp.Add(new SqlParameter("IMPORTO", record.Importo));
                lp.Add(new SqlParameter("DebitoInAperturaPratica", record.DebitoInAperturaPratica));
                lp.Add(new SqlParameter("DebitoInChiusuraPratica", record.DebitoInChiusuraPratica));
                lp.Add(new SqlParameter("IDOPERATORE", record.Operatore.ID));
                lp.Add(new SqlParameter("ANNOTAZIONI", record.Annotazioni));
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
        private bool Update(ModalitaIncasso record)
        {
            try
            {
                string st = "UPDATE Incassi.ModalitaIncasso SET DESCRIZIONE = @DESCRIZIONE  WHERE ID=@ID";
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
        private bool Update(TipoIncasso record)
        {
            try
            {
                string st = "UPDATE Incassi.TipoIncasso SET DESCRIZIONE = @DESCRIZIONE  WHERE ID=@ID";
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

        private bool Insert(Buono record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Incassi.Buoni (CODICE,IMPORTO,DATAREGISTRAZIONE,UTILIZZATO,DATAUTILIZZO) VALUES (@CODICE,@IMPORTO,@DATAREGISTRAZIONE,@UTILIZZATO,@DATAUTILIZZO);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("CODICE", record.Codice));
                lp.Add(new SqlParameter("IMPORTO", record.Importo));
                lp.Add(new SqlParameter("DATAREGISTRAZIONE", DateTime.Now));
                lp.Add(new SqlParameter("UTILIZZATO", record.Utilizzato));
                lp.Add(new SqlParameter("DATAUTILIZZO", record.DataUtilizzo));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(Incasso record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Incassi.VociIncasso (DATA,CODICELOTTERIA,IDVENDITA,IDTIPOVOCE,TIPOOPERAZIONE,IDMODALITAINCASSO,IDBUONO,IDVOUCHER,IDPACK,IDPUNTOVENDITA,IDSETTORE,IMPORTO,DebitoInAperturaPratica,DebitoInChiusuraPratica,IDOPERATORE,ANNOTAZIONI,DATAREGISTRAZIONE) " +
                    "VALUES " +
                    "(@DATA,@CODICELOTTERIA,@IDVENDITA,@IDTIPOVOCE,@TIPOOPERAZIONE,@IDMODALITAINCASSO,@IDBUONO,@IDVOUCHER,@IDPACK,@IDPUNTOVENDITA,@IDSETTORE,@IMPORTO,@DebitoInAperturaPratica,@DebitoInChiusuraPratica,@IDOPERATORE,@ANNOTAZIONI,@DATAREGISTRAZIONE);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("DATA", record.Data));
                lp.Add(new SqlParameter("CODICELOTTERIA", record.CodiceLotteria));
                lp.Add(new SqlParameter("IDVENDITA", record.Vendita.ID));
                lp.Add(new SqlParameter("IDTIPOVOCE", record.TipoIncasso.ID));
                lp.Add(new SqlParameter("TIPOOPERAZIONE", record.TipoOperazione));
                lp.Add(new SqlParameter("IDMODALITAINCASSO", record.ModalitaIncasso.ID));
                lp.Add(new SqlParameter("IDBUONO", record.Buono.ID));
                
                if (record.Voucher!=null)
                    lp.Add(new SqlParameter("IDVOUCHER", record.Voucher.ID));
                else
                    lp.Add(new SqlParameter("IDVOUCHER", 0));

                
                if (record.Pack != null)
                    lp.Add(new SqlParameter("IDPACK", record.Pack.ID));
                else
                    lp.Add(new SqlParameter("IDPACK", 0));

                
                lp.Add(new SqlParameter("IDPUNTOVENDITA", record.PuntoVendita.ID));
                lp.Add(new SqlParameter("IDSETTORE", record.Settore.ID));
                lp.Add(new SqlParameter("IMPORTO", record.Importo));
                lp.Add(new SqlParameter("DebitoInAperturaPratica", record.DebitoInAperturaPratica));
                lp.Add(new SqlParameter("DebitoInChiusuraPratica", record.DebitoInChiusuraPratica));
                lp.Add(new SqlParameter("IDOPERATORE", record.Operatore.ID));
                lp.Add(new SqlParameter("ANNOTAZIONI", record.Annotazioni));
                lp.Add(new SqlParameter("DATAREGISTRAZIONE", DateTime.Now));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                conn.GetReturnValueFromStoredInt("SetProgressivoTipoIncasso");
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(ModalitaIncasso record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Incassi.ModalitaIncasso (DESCRIZIONE) VALUES (@DESCRIZIONE)");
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
        private bool Insert(TipoIncasso record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Incassi.TipoIncasso (DESCRIZIONE) VALUES (@DESCRIZIONE)");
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
