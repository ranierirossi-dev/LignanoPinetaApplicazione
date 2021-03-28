using Crud;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Fatture;

namespace Repository.ManagerArchivi
{
    public class ClasseFatturazione
    {
        private readonly Crud.ConnessioneSql conn;

        private readonly Proxy.ProxyArchivi proxyLocale;

        public ClasseFatturazione(string connectionString)
        {
            conn = new Crud.ConnessioneSql(connectionString);
            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder(connectionString);
            proxyLocale = new Proxy.ProxyArchivi(sb.DataSource, sb.InitialCatalog, sb.UserID, sb.Password);
        }
        public int GetIdNuovaFattura(DateTime data, string numero, int idanagrafica)
        {
            string sql = "  INSERT INTO[Fatture].[Testate] " +
                          " ([IDTipoDocumento],[Data],[Numero],[IDAnagrafica]) " +
                          " VALUES " +
                          " ((SELECT ID FROM Fatture.TipiDocumento WHERE DESCRIZIONE = 'FATTURA'), @DATA, @NUMERO, @IDANAGRAFICA); " +
                          " SELECT SCOPE_IDENTITY();";

            return Convert.ToInt32(conn.GetDataTable(sql, new List<SqlParameter>() { 
                new SqlParameter("data", data),
                new SqlParameter("numero",numero),
                new SqlParameter("idanagrafica",idanagrafica)
            }).Rows[0][0]);
        }
        public int GetIdNuovaRigaFattura(int idvendita, int idfattura, string descrizione, decimal qta, decimal importoLordo, int percIva)
        {
            string sql = "INSERT INTO [Fatture].[Righe] " +
                        " ([IDTestata],[Descrizione],[Qta],[Importo],[Totale], PercIva) " +
                        " VALUES " +
                        " (@idf, @DESC, @QTA, @LORDO, @QTA * @LORDO, @PercIva); " +
                        " SELECT SCOPE_IDENTITY();";

            conn.ExecuteSql($"UPDATE OCCUPAZIONE.VENDITE SET N_FATTURA = (SELECT NUMERO FROM FATTURE.TESTATE WHERE ID = {idfattura}),  D_FATTURA = (SELECT DATA FROM FATTURE.TESTATE WHERE ID = {idfattura}) WHERE ID = {idvendita}");

            return Convert.ToInt32(conn.GetDataTable(sql, new List<SqlParameter>() {
                new SqlParameter("idf", idfattura),
                new SqlParameter("desc",descrizione),
                new SqlParameter("qta",qta),
                new SqlParameter("lordo",importoLordo),
                new SqlParameter("perciva",percIva)
            }).Rows[0][0]);

            
            

        }

        public List<FatturaTesta> ListaFatture(int anno)
        {
            string sql = $"SELECT T.*, ISNULL(N.CCR,'') CCR, ISNULL(N.CODICE_ESOLVER,'') CODICE_ESOLVER, N.COGNOME, N.NOME, N.RAGIONESOCIALE FROM FATTURE.TESTATE T LEFT JOIN ANAGRAFICHE.NOMINATIVI N ON T.IDANAGRAFICA=N.ID WHERE YEAR(T.DATA) = {anno.ToString()} ORDER BY T.DATA DESC, T.NUMERO DESC";
            DataTable dt = conn.GetDataTable(sql);
            List<FatturaTesta> testate = dt.DataTableToList<FatturaTesta>();

            sql = $"SELECT R.* FROM FATTURE.RIGHE R JOIN FATTURE.TESTATE T ON T.ID=R.IDTESTATA WHERE YEAR(T.DATA) = {anno.ToString()} ORDER BY R.IDTESTATA ASC, R.ID";
            DataTable dtR = conn.GetDataTable(sql);
            List<FatturaRiga> righe = dtR.DataTableToList<FatturaRiga>();


            foreach (FatturaTesta testa in testate)
            {
                List<FatturaRiga> tRighe = new List<FatturaRiga>();
                testa.Righe = righe.Where(x => x.IDTestata == testa.Id).OrderBy(x => x.Id).ToList();
            }

            return testate;
        }
        public List<DaFatturare> GetDaFatturare()
        {
            DataTable dt = conn.GetDataTable("SELECT * FROM LISTADAFATTURARE order by ragionesociale, idconvenzione, dal");
            return dt.DataTableToList<DaFatturare>();
        }


    }
}
