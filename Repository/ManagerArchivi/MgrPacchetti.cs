using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Repository.Pacchetti;

namespace Repository.ManagerArchivi
{
    public class MgrPacchetti : IArchivi
    {

        private readonly Crud.ConnessioneSql conn;

        public MgrPacchetti(string server, string database, string username, string password)
        {
            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder();
            sb.DataSource = server; sb.InitialCatalog = database; sb.UserID = username; sb.Password = password;
            conn = new Crud.ConnessioneSql(sb.ConnectionString);
        }

        public List<Materiale> GetMateriale()
        {
            return conn.GetDataTable("SELECT * FROM Pacchetti.Materiale WHERE ANNULLATO=0 ORDER BY DESCRIZIONE").TransformToList<Materiale>();
        }

        public List<Pacchetto> GetPacchetti()
        {
            List<Pacchetto> lpacc = conn.GetDataTable("SELECT * FROM Pacchetti.Pacchetti WHERE ANNULLATO=0 ORDER BY DESCRIZIONE").TransformToList<Pacchetto>();
            List<Materiale> lmat = conn.GetDataTable("SELECT * FROM Pacchetti.Materiale WHERE ANNULLATO=0 ORDER BY DESCRIZIONE").TransformToList<Materiale>();
            List<ComposizionePacchetto> lcomposizione = conn.GetDataTable("SELECT * FROM Pacchetti.PacchettiComposizione WHERE ANNULLATO=0 ORDER BY IDPACCHETTO").TransformToList<ComposizionePacchetto>();
            List<Iva> liva = GetTabellaIva();

            foreach (ComposizionePacchetto item in lcomposizione)
            {
                if (lpacc.Exists(p=> p.ID==item.Pacchetto.ID))
                    item.Pacchetto=lpacc.Single(p=>p.ID==item.Pacchetto.ID);
                
                if (lmat.Exists(m=> m.ID==item.Materiale.ID))
                    item.Materiale = lmat.Single(m=>m.ID==item.Materiale.ID);
            }


            foreach (Pacchetto pacc in lpacc)
            {
                var composizionePacchetto = lcomposizione.Where(p => p.Pacchetto.ID == pacc.ID);
                if (composizionePacchetto.ToList().Count > 0)
                    pacc.Composizione = composizionePacchetto.ToList();

                var aliquota = liva.Where(m => m.ID == pacc.Iva.ID);
                if (aliquota.ToList().Count>0)
                    pacc.Iva = aliquota.First();
            
            }
            return lpacc;
        }

        public List<Iva> GetTabellaIva()
        {
            return conn.GetDataTable("SELECT * FROM Pacchetti.Iva WHERE ANNULLATO=0 ORDER BY DESCRIZIONE").TransformToList<Iva>();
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
                if (typeof(T).Equals(typeof(Iva)))
                {
                    return Delete(record as Iva);
                }
                if (typeof(T).Equals(typeof(Materiale)))
                {
                    return Delete(record as Materiale);
                }
                if (typeof(T).Equals(typeof(Pacchetto)))
                {
                    return Delete(record as Pacchetto);
                }
                if (typeof(T).Equals(typeof(ComposizionePacchetto)))
                {
                    return Delete(record as ComposizionePacchetto);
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
                if (typeof(T).Equals(typeof(Iva)))
                {
                    return Exist(record as Iva);
                }
                if (typeof(T).Equals(typeof(Materiale)))
                {
                    return Exist(record as Materiale);
                }
                if (typeof(T).Equals(typeof(Pacchetto)))
                {
                    return Exist(record as Pacchetto);
                }
                if (typeof(T).Equals(typeof(ComposizionePacchetto)))
                {
                    return Exist(record as ComposizionePacchetto);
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
                if (typeof(T).Equals(typeof(Iva)))
                {
                    return Insert(record as Iva);
                }
                if (typeof(T).Equals(typeof(Materiale)))
                {
                    return Insert(record as Materiale);
                }
                if (typeof(T).Equals(typeof(Pacchetto)))
                {
                    return Insert(record as Pacchetto);
                }
                if (typeof(T).Equals(typeof(ComposizionePacchetto)))
                {
                    return Insert(record as ComposizionePacchetto);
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
                if (typeof(T).Equals(typeof(Iva)))
                {
                    return Update(record as Iva);
                }
                if (typeof(T).Equals(typeof(Materiale)))
                {
                    return Update(record as Materiale);
                }
                if (typeof(T).Equals(typeof(Pacchetto)))
                {
                    return Update(record as Pacchetto);
                }
                if (typeof(T).Equals(typeof(ComposizionePacchetto)))
                {
                    return Update(record as ComposizionePacchetto);
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private bool Exist(Materiale record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Pacchetti.Materiale WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Pacchetto record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Pacchetti.Pacchetti WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(ComposizionePacchetto record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Pacchetti.PacchettiComposizione WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(Iva record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Pacchetti.Iva WHERE ID=@ID", lp);
            return dt.Rows.Count > 0 ? true : false;
        }

        private bool Delete(Materiale record)
        {
            try
            {
                string st = "UPDATE Pacchetti.Materiale SET ANNULLATO=1 WHERE ID = @ID";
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
        private bool Delete(Pacchetto record)
        {
            try
            {
                string st = "UPDATE Pacchetti.Pacchetti SET ANNULLATO=1  WHERE ID = @ID";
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
        private bool Delete(ComposizionePacchetto record)
        {
            try
            {
                string st = "UPDATE Pacchetti.PacchettiComposizione SET ANNULLATO=1 WHERE ID=@ID";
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
        private bool Delete(Iva record)
        {
            try
            {
                string st = "UPDATE Pacchetti.Iva SET ANNULLATO=1 WHERE ID = @ID";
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
        
        private bool Update(Materiale record)
        {
            try
            {
                string st = "UPDATE Pacchetti.Materiale SET DESCRIZIONE=@DESCRIZIONE WHERE ID = @ID";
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
        private bool Update(Pacchetto record)
        {
            try
            {
                string st = "UPDATE Pacchetti.Pacchetti SET SIGLA=@SIGLA, DESCRIZIONE=@DESCRIZIONE, DESCRIZIONEESTESA=@DESCRIZIONEESTESA, PRODOTTO=@PRODOTTO, ACCESSORIO = @ACCESSORIO, EXTRA = @EXTRA, PACK=@PACK, RICHIEDI_PERIODO=@RICHIEDI_PERIODO, IDIVA=@IDIVA, COLORE=@COLORE WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("SIGLA", record.Sigla));
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("DESCRIZIONEESTESA", record.DescrizioneEstesa));

                lp.Add(new SqlParameter("PRODOTTO", record.IsProdotto));
                lp.Add(new SqlParameter("ACCESSORIO", record.IsAccessorio));
                lp.Add(new SqlParameter("EXTRA", record.IsExtra));
                lp.Add(new SqlParameter("PACK", record.IsPack));

                lp.Add(new SqlParameter("Richiedi_Periodo", record.RichiediPeriodo));

                lp.Add(new SqlParameter("REPARTOFISCALE", record.RepartoFiscale));
                lp.Add(new SqlParameter("IDIVA", record.Iva.ID));
                lp.Add(new SqlParameter("COLORE", record.Colore.ToArgb()));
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
        private bool Update(ComposizionePacchetto record)
        {
            try
            {
                string st = "UPDATE Pacchetti.PacchettiComposizione SET QTA=@QTA, IDPACCHETTO=@IDPACCHETTO, IDMATERIALE=@IDMATERIALE WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("QTA", record.Qta));
                lp.Add(new SqlParameter("IDPACCHETTO", record.Pacchetto.ID));
                lp.Add(new SqlParameter("IDMATERIALE", record.Materiale.ID));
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
        private bool Update(Iva record)
        {
            try
            {
                string st = "UPDATE Pacchetti.Iva SET SIGLA=@SIGLA,DESCRIZIONE=@DESCRIZIONE,ALIQUOTA=@ALIQUOTA WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("SIGLA", record.Sigla));
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("ALIQUOTA", record.Aliquota));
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
       

        private bool Insert(Materiale record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Pacchetti.Materiale (DESCRIZIONE) VALUES (@DESCRIZIONE);");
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
        private bool Insert(Pacchetto record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Pacchetti.Pacchetti (SIGLA, DESCRIZIONE, DESCRIZIONEESTESA, PRODOTTO, ACCESSORIO, EXTRA, PACK, RICHIEDI_PERIODO, REPARTOFISCALE, IDIVA, COLORE) VALUES (@SIGLA, @DESCRIZIONE, @DESCRIZIONEESTESA, @PRODOTTO, @ACCESSORIO, @EXTRA, @PACK, @RICHIEDI_PERIODO, @REPARTOFISCALE, @IDIVA, @COLORE);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("SIGLA", record.Sigla));
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("DESCRIZIONEESTESA", record.DescrizioneEstesa));

                lp.Add(new SqlParameter("PRODOTTO", record.IsProdotto));
                lp.Add(new SqlParameter("ACCESSORIO", record.IsAccessorio));
                lp.Add(new SqlParameter("EXTRA", record.IsExtra));
                lp.Add(new SqlParameter("PACK", record.IsPack));

                lp.Add(new SqlParameter("Richiedi_Periodo", record.RichiediPeriodo));

                lp.Add(new SqlParameter("REPARTOFISCALE", record.RepartoFiscale));
                lp.Add(new SqlParameter("IDIVA", record.Iva.ID));
                lp.Add(new SqlParameter("COLORE", record.Colore.ToArgb()));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(ComposizionePacchetto record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Pacchetti.PacchettiComposizione (IDPACCHETTO, IDMATERIALE, QTA) VALUES (@IDPACCHETTO, @IDMATERIALE, @QTA);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDPACCHETTO", record.Pacchetto.ID));
                lp.Add(new SqlParameter("IDMATERIALE", record.Materiale.ID));
                lp.Add(new SqlParameter("QTA", record.Qta));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(Iva record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Pacchetti.Iva (SIGLA, DESCRIZIONE, ALIQUOTA) VALUES (@SIGLA, @DESCRIZIONE, @ALIQUOTA);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("SIGLA", record.Sigla));
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("ALIQUOTA", record.Aliquota));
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
