using System.Data;
using System.Data.SqlClient;
using Repository.Mappa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Repository.Listini;
using Repository.Pacchetti;
using Repository.Anagrafiche;

namespace Repository.ManagerArchivi
{
    public class MgrMappa : IArchivi
    {
        private readonly Crud.ConnessioneSql conn;

        public MgrMappa(string server, string database, string username, string password)
        {
            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder();
            sb.DataSource = server; sb.InitialCatalog = database; sb.UserID = username; sb.Password = password;
            conn = new Crud.ConnessioneSql(sb.ConnectionString);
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

        public List<Settore> GetSettori()
        {
            var zone = GetZone();

            List<Settore> lista = new List<Settore>();
            foreach (Zona zona in zone)
            {
                lista.AddRange(zona.Settori);
            }
            return lista;
        }

        public List<Posto> GetPosti(Settore s)
        {

            List<SqlParameter> listaparametri = new List<SqlParameter>();
            listaparametri.Add(new SqlParameter("IDSETTORE", s.ID));

            DataSet ds = conn.GetDatasetFromStored("GetPosti", listaparametri);

            List<Posto> lp = ds.Tables[0].TransformToList<Posto>();
            List<Settore> ls = ds.Tables[1].TransformToList<Settore>();
            List<Posizione> lpos = ds.Tables[2].TransformToList<Posizione>();
            List<Pacchetto> lpac = ds.Tables[3].TransformToList<Pacchetto>();
            List<Zona> lzon = ds.Tables[4].TransformToList<Zona>();
            List<Bagnino> lbag = ds.Tables[5].TransformToList<Bagnino>();
            List<Convenzione> lcon = ds.Tables[6].TransformToList<Convenzione>();

            ls.ForEach(settore =>
                {
                    Zona z = lzon.Find(zona => zona.ID == settore.Zona.ID);
                    if (z != null) settore.Zona = z;
                });

            lp.ForEach(p =>
                {
                    Settore settore = ls.Find(isettore => isettore.ID == p.Settore.ID);
                    if (settore != null) p.Settore = settore;

                    Posizione posizione = lpos.Find(ipos => ipos.ID == p.Posizione.ID);
                    if (posizione != null) p.Posizione = posizione;

                    Pacchetto pacchetto = lpac.Find(ipacchetto => ipacchetto.ID == p.PacchettoPredefinito.ID);
                    if (pacchetto != null) p.PacchettoPredefinito = pacchetto;

                    Bagnino bag = lbag.Find(ibag => ibag.ID == p.BagninoPredefinito.ID);
                    if (bag != null) p.BagninoPredefinito = bag;

                    Convenzione con = lcon.Find(icon => icon.ID == p.ConvenzionePredefinita.ID);
                    if (con != null) p.ConvenzionePredefinita= con;



                });
            return lp;
        }

        public List<ElementoGrafico> GetElementiGrafici(Settore s)
        {
            List<SqlParameter> listaparametri = new List<SqlParameter>();
            listaparametri.Add(new SqlParameter("IDSETTORE", s.ID));
            DataSet ds = conn.GetDatasetFromStored("GetElementiGrafici", listaparametri);

            List<ElementoGrafico> lp = ds.Tables[0].TransformToList<ElementoGrafico>();
            List<Settore> ls = ds.Tables[1].TransformToList<Settore>();
            List<Zona> lzon = ds.Tables[2].TransformToList<Zona>();

            if (lzon.Exists(z => z.ID == ls[0].Zona.ID))
            {
                ls[0].Zona = lzon.Single(z => z.ID == ls[0].Zona.ID);
            }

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
                if (typeof(T).Equals(typeof(ElementoGrafico)))
                {
                    return Delete(record as ElementoGrafico);
                }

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
                if (typeof(T).Equals(typeof(PuntoVenditaSettore)))
                {
                    return Delete(record as PuntoVenditaSettore);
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
                if (typeof(T).Equals(typeof(ElementoGrafico)))
                {
                    return Exist(record as ElementoGrafico);
                }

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
                if (typeof(T).Equals(typeof(PuntoVenditaSettore)))
                {
                    return Exist(record as PuntoVenditaSettore);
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
                if (typeof(T).Equals(typeof(ElementoGrafico)))
                {
                    return Insert(record as ElementoGrafico);
                }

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

                if (typeof(T).Equals(typeof(PuntoVenditaSettore)))
                {
                    return Insert(record as PuntoVenditaSettore);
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
                if (typeof(T).Equals(typeof(ElementoGrafico)))
                {
                    return Update(record as ElementoGrafico);
                }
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
                if (typeof(T).Equals(typeof(PuntoVenditaSettore)))
                {
                    return Update(record as PuntoVenditaSettore);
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
        private bool Exist(PuntoVenditaSettore record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("IDP", record.PuntoVendita.ID));
            lp.Add(new SqlParameter("IDS", record.Settore.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Mappa.PuntoVenditaSettore WHERE IDPUNTOVENDITA=@IDP AND IDSETTORE=@IDS", lp);
            return dt.Rows.Count > 0 ? true : false;
        }
        private bool Exist(ElementoGrafico record)
        {
            List<SqlParameter> lp = new List<SqlParameter>();
            lp.Add(new SqlParameter("ID", record.ID));
            DataTable dt = conn.GetDataTable("SELECT * FROM Mappa.ElementiGrafici WHERE ID=@ID;", lp);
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
            if (record == null) return true;
            try
            {
                string st = "DELETE FROM Mappa.Posti  WHERE IDSETTORE = @IDSETTORE AND RIGA=@RIGA AND COLONNA=@COLONNA";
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
        private bool Delete(PuntoVenditaSettore record)
        {
            try
            {
                string st = "DELETE FROM Mappa.PuntoVenditaSettore WHERE IDPUNTOVENDITA = @IDP AND IDSETTORE = @IDS";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDP", record.PuntoVendita.ID));
                lp.Add(new SqlParameter("IDS", record.Settore.ID));
                conn.ExecuteSql(st, lp);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private bool Delete(ElementoGrafico record)
        {
            try
            {
                string st = "DELETE FROM Mappa.ElementiGrafici  WHERE ID= @ID";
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
                string st = "UPDATE Mappa.Settori SET MQCALPESTABILI=@MQCALPESTABILI, MQCOVID19=@MQCOVID19,  P1X=@P1X, P1Y=@P1Y, P2X=@P2X, P2Y=@P2Y, P3X=@P3X, P3Y=@P3Y, P4X=@P4X, P4Y=@P4Y, IDZONA=@IDZONA, DESCRIZIONE = @DESCRIZIONE, RIGHE=@RIGHE, COLONNE=@COLONNE WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDZONA", record.Zona.ID));
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("RIGHE", record.Righe));
                lp.Add(new SqlParameter("COLONNE", record.Colonne));

                lp.Add(new SqlParameter("MQCALPESTABILI", record.MqCalpestabili));
                lp.Add(new SqlParameter("MQCOVID19", record.MqPaxCovid));


                lp.Add(new SqlParameter("P1X", record.P1.X));
                lp.Add(new SqlParameter("P1Y", record.P1.Y));

                lp.Add(new SqlParameter("P2X", record.P2.X));
                lp.Add(new SqlParameter("P2Y", record.P2.Y));

                lp.Add(new SqlParameter("P3X", record.P3.X));
                lp.Add(new SqlParameter("P3Y", record.P3.Y));
                
                lp.Add(new SqlParameter("P4X", record.P4.X));
                lp.Add(new SqlParameter("P4Y", record.P4.Y));

                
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
                string st = "UPDATE Mappa.Posti SET IDCONVENZIONEPREDEFINITA=@IDCONVENZIONE, IDPOSIZIONE=@IDPOSIZIONE, IDPACCHETTOPREDEFINITO=@IDPACCHETTO, IDBAGNINO=@IDBAGNINO, INSEGNA=@INSEGNA, INSEGNA2=@INSEGNA2, VISIBILE=@VISIBILE, CX=@CX, CY=@CY,DW=@DW, DH=@DH WHERE IDSETTORE = @IDSETTORE AND RIGA=@RIGA AND COLONNA=@COLONNA";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDCONVENZIONE", record.ConvenzionePredefinita.ID));

                lp.Add(new SqlParameter("IDPOSIZIONE", record.Posizione.ID));
                lp.Add(new SqlParameter("IDPACCHETTO", record.PacchettoPredefinito.ID));
                lp.Add(new SqlParameter("IDBAGNINO", record.BagninoPredefinito.ID));
                lp.Add(new SqlParameter("INSEGNA", record.Insegna));
                lp.Add(new SqlParameter("INSEGNA2", record.Insegna2));
                lp.Add(new SqlParameter("VISIBILE", record.Visibile));
                lp.Add(new SqlParameter("CX", record.Origine.X));
                lp.Add(new SqlParameter("CY", record.Origine.Y));
                lp.Add(new SqlParameter("DW", record.Dimensioni.Width));
                lp.Add(new SqlParameter("DH", record.Dimensioni.Height));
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
        private bool Update(PuntoVenditaSettore record)
        {
            try
            {
                string st = "UPDATE Mappa.PuntoVenditaSettore SET IDSETTORE=@IDS, IDPUNTOVENDITA=@IDP WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDS", record.Settore.ID));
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
        private bool Update(ElementoGrafico record)
        {
            try
            {
                string st = "UPDATE Mappa.ElementiGrafici SET TIPO=@TIPO, IDSETTORE=@IDSETTORE, INSEGNA=@INSEGNA, CX=@CX, CY=@CY, DW=@DW, DH=@DH, COLOREBG=@COLOREBG, COLOREBORDER=@COLOREBORDER, IMAGEFILE=@IMAGEFILE WHERE ID = @ID";
                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("TIPO", record.TipoElemento));
                lp.Add(new SqlParameter("IDSETTORE", record.Settore.ID));
                lp.Add(new SqlParameter("INSEGNA", record.Insegna));
                lp.Add(new SqlParameter("CX", record.Origine.X));
                lp.Add(new SqlParameter("CY", record.Origine.Y));
                lp.Add(new SqlParameter("DW", record.Dimensioni.Width));
                lp.Add(new SqlParameter("DH", record.Dimensioni.Height));
                lp.Add(new SqlParameter("COLOREBG", record.BackGroundColor.ToArgb()));
                lp.Add(new SqlParameter("COLOREBORDER", record.BorderColor.ToArgb()));
                lp.Add(new SqlParameter("IMAGEFILE", record.ImageFile));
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
                sb.Append("INSERT INTO Mappa.Settori (IDZONA, DESCRIZIONE, RIGHE, COLONNE, P1X, P1Y, P2X, P2Y, P3X, P3Y, P4X, P4Y, MQCALPESTABILI, MQCOVID19) VALUES (@IDZONA, @DESCRIZIONE, @RIGHE, @COLONNE, @P1X, @P1Y, @P2X, @P2Y, @P3X, @P3Y, @P4X, @P4Y, @MQCALPESTABILI, @MQCOVID19);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDZONA", record.Zona.ID));
                lp.Add(new SqlParameter("DESCRIZIONE", record.Descrizione));
                lp.Add(new SqlParameter("RIGHE", record.Righe));
                lp.Add(new SqlParameter("COLONNE", record.Colonne));
                lp.Add(new SqlParameter("P1X", record.P1.X));
                lp.Add(new SqlParameter("P1Y", record.P1.Y));

                lp.Add(new SqlParameter("P2X", record.P2.X));
                lp.Add(new SqlParameter("P2Y", record.P2.Y));

                lp.Add(new SqlParameter("P3X", record.P3.X));
                lp.Add(new SqlParameter("P3Y", record.P3.Y));

                lp.Add(new SqlParameter("P4X", record.P4.X));
                lp.Add(new SqlParameter("P4Y", record.P4.Y));

                lp.Add(new SqlParameter("MQCALPESTABILI", record.P4.X));
                lp.Add(new SqlParameter("MQCOVID19", record.P4.Y));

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
                sb.Append("INSERT INTO Mappa.Posti (IDCONVENZIONEPREDEFINITA, IDPOSIZIONE, IDPACCHETTOPREDEFINITO, IDSETTORE, IDBAGNINO, RIGA, COLONNA, INSEGNA, INSEGNA2, VISIBILE, CX, CY,DW,DH) VALUES (@IDPOSIZIONE, @IDPACCHETTO, @IDSETTORE, @IDBAGNINO, @RIGA, @COLONNA, @INSEGNA, @INSEGNA2, @VISIBILE, @CX, @CY,@DW,@DH);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDCONVENZIONE", record.ConvenzionePredefinita.ID));
                lp.Add(new SqlParameter("IDPOSIZIONE", record.Posizione.ID));
                lp.Add(new SqlParameter("IDPACCHETTO", record.PacchettoPredefinito.ID));
                lp.Add(new SqlParameter("IDSETTORE", record.Settore.ID));
                lp.Add(new SqlParameter("IDBAGNINO", record.BagninoPredefinito.ID));
                lp.Add(new SqlParameter("RIGA", record.Riga));
                lp.Add(new SqlParameter("COLONNA", record.Colonna));
                lp.Add(new SqlParameter("INSEGNA", record.Insegna));
                lp.Add(new SqlParameter("INSEGNA2", record.Insegna2));
                lp.Add(new SqlParameter("VISIBILE", record.Visibile));
                lp.Add(new SqlParameter("CX", record.Origine.X));
                lp.Add(new SqlParameter("CY", record.Origine.Y));
                lp.Add(new SqlParameter("DW", record.Dimensioni.Width));
                lp.Add(new SqlParameter("DH", record.Dimensioni.Height));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(PuntoVenditaSettore record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Mappa.PuntoVenditaSettore (IDSETTORE, IDPUNTOVENDITA) VALUES (@IDS, @IDP);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("IDS", record.Settore.ID));
                lp.Add(new SqlParameter("IDP", record.PuntoVendita.ID));
                record.ID = (int)(decimal)conn.GetDataTable(sb.ToString(), lp).Rows[0][0];
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool Insert(ElementoGrafico record)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("INSERT INTO Mappa.ELEMENTIGRAFICI (TIPO, IDSETTORE, INSEGNA, CX, CY, DW, DH, COLOREBG, COLOREBORDER, IMAGEFILE) VALUES (@TIPO, @IDSETTORE, @INSEGNA, @CX, @CY, @DW, @DH, @COLOREBG, @COLOREBORDER, @IMAGEFILE);");
                sb.Append(" SELECT SCOPE_IDENTITY() AS NEWID;");

                List<SqlParameter> lp = new List<SqlParameter>();
                lp.Add(new SqlParameter("TIPO", record.TipoElemento));
                lp.Add(new SqlParameter("IDSETTORE", record.Settore.ID));
                lp.Add(new SqlParameter("INSEGNA", record.Insegna));
                lp.Add(new SqlParameter("CX", record.Origine.X));
                lp.Add(new SqlParameter("CY", record.Origine.Y));
                lp.Add(new SqlParameter("DW", record.Dimensioni.Width));
                lp.Add(new SqlParameter("DH", record.Dimensioni.Height));
                lp.Add(new SqlParameter("COLOREBG", record.BackGroundColor.ToArgb()));
                lp.Add(new SqlParameter("COLOREBORDER", record.BorderColor.ToArgb()));
                lp.Add(new SqlParameter("IMAGEFILE", record.ImageFile));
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
