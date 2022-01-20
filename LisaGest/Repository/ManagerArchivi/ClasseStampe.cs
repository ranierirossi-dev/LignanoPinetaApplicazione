using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Anagrafiche;
using System.Data;
using Repository.Occupazione;

namespace Repository.ManagerArchivi
{
    public class ClasseStampe
    {
        private readonly Crud.ConnessioneSql conn;

        public ClasseStampe(string server, string database, string username, string password)
        {
            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder();
            sb.DataSource = server; sb.InitialCatalog = database; sb.UserID = username; sb.Password = password;
            conn = new Crud.ConnessioneSql(sb.ConnectionString);
        }

        public void ScriviRigaChiusura(Vendita v, string puntovendita, string tipooperazione, string tipovoceincasso, decimal importo, string operatore, string zona)
        {
            //List<SqlParameter> listaparametri = new List<SqlParameter>();

            //if (v.PuntoVendita.Insegna.ToLower()=="internet")
            //    listaparametri.Add(new SqlParameter("pv", puntovendita));
            //else
            //    listaparametri.Add(new SqlParameter("pv", v.PuntoVendita.Insegna));


            //listaparametri.Add(new SqlParameter("idvendita", v.ID));
            //listaparametri.Add(new SqlParameter("tipooperazione", tipooperazione));
            //listaparametri.Add(new SqlParameter("tipovoceincasso", tipovoceincasso));
            //listaparametri.Add(new SqlParameter("importo", importo));
            //listaparametri.Add(new SqlParameter("operatore", operatore));
            //listaparametri.Add(new SqlParameter("zona", zona));
            //string s = "INSERT INTO incassi.chiusure (PUNTOVENDITA, IDVENDITA, DATAORA, TIPOOPERAZIONE, TIPOVOCEINCASSO, IMPORTO, OPERATORE, ZONA) VALUES (@PV,@IDVENDITA,GETDATE(),@TIPOOPERAZIONE, @TIPOVOCEINCASSO, @IMPORTO,@OPERATORE,@ZONA)";
            //conn.ExecuteSql(s, listaparametri);
        }


        public List<VoceChiusura> GetChiusura(PuntoVendita pv, DateTime data)
        {
            List<SqlParameter> listaparametri = new List<SqlParameter>();
            listaparametri.Add(new SqlParameter("puntovendita", pv.Insegna));
            listaparametri.Add(new SqlParameter("data", data));
            DataSet ds = conn.GetDatasetFromStored("GetChiusuraPuntoVendita", listaparametri);

            List<VoceChiusura> lista = new List<VoceChiusura>();
            foreach (DataRow riga in ds.Tables[0].Rows)
            {
                VoceChiusura v = new VoceChiusura();
                v.Data = riga["dataora"].ValoreCampo<DateTime>();
                v.PuntoVendita = riga["puntovendita"].ValoreCampo<string>();
                v.IDVendita = riga["idvendita"].ValoreCampo<int>();
                v.TipoOperazione = riga["tipooperazione"].ValoreCampo<string>();
                v.TipoVoceIncasso = riga["tipovoceincasso"].ValoreCampo<string>();
                v.Importo = riga["importo"].ValoreCampo<decimal>();
                v.Operatore = riga["operatore"].ValoreCampo<string>();
                v.Colonna = riga["colonna"].ValoreCampo<int>();
                v.Zona = riga["ZONA"].ValoreCampo<string>();
                lista.Add(v);
            }


            return lista;
        }
    }
}
