using Crud;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ImportaFattureDaSergio
{
    class Program
    {
        static void Main(string[] args)
        {
            ReadFatture f = new ReadFatture();
            string a = f.GetFatture().Result;

            mainFattura m = JsonConvert.DeserializeObject<mainFattura>(a);

            List<fattura> fatt = JsonConvert.DeserializeObject<List<fattura>>(m.dati);

            List<tabellaLI> tabellaLIs = new List<tabellaLI>();
            foreach (fattura fattura in fatt)
            {
                double totale = Math.Round(fattura.ImportoPagato,2);
                double imponibile = totale / 1.22f;
                imponibile = Math.Round(imponibile,2);
                double importoiva = totale - imponibile;


                tabellaLI t = new tabellaLI()
                {
                    RagioneSociale = fattura.Cognome + " " + fattura.Nome,
                    CodiceCliente = fattura.CodiceCliente,
                    Indirizzo = fattura.Indirizzo,
                    Cap = fattura.Cap,
                    Localita = fattura.CittaResidenza,
                    Provincia = fattura.ProvinciaResidenza,
                    Stato = fattura.StatoResidenza.ToUpper(),
                    CodiceFiscale = fattura.CodiceFiscale,
                    PartitaIva = "00000000000",
                    Name = fattura.Nome,
                    LastName = fattura.Cognome,
                    NaturalPerson = "1",
                    DateOfBirth = fattura.DataNascita == "0000-00-00" ? new DateTime(1900, 01, 01) : DateTime.Parse(fattura.DataNascita),

                    Anno = DateTime.Today.Year,
                    Data = DateTime.Parse(fattura.DataFattura),
                    Numero = fattura.NumeroFattura,
                    SaleDocId = Convert.ToInt32(fattura.NumeroFattura),

                    Qta = 1,
                    DescrizioneRiga = "RICAVI SPIAGGIA FATTURA ONLINE",

                    Imponibile = imponibile,
                    Imposta = importoiva,
                    PercentualeIva = 22,
                    ImportoIvato = totale,
                    Totale = totale,

                    IPACode = fattura.CodiceDestinatario,

                    CondPagamento = fattura.Pagamento,
                    ServiceOffset = "65010003",
                    ModelloContabile = ""
                };
                tabellaLIs.Add(t);
            }
            foreach (tabellaLI item in tabellaLIs)
            {
                if (item.Stato != "IT")
                {
                    item.PartitaIva = item.LastName + item.Name;
                    item.IPACode = "XXXXXXX";
                }
                else
                {
                    item.PartitaIva = "";
                    item.IPACode = "0000000";
                }

                if (item.Cap.Length != 5)
                    item.Cap = "00000";

                if (item.CondPagamento == "paypal")
                {
                    item.CondPagamento = "RDFT";
                    item.ModelloContabile = "FESP";
                }
                if (item.CondPagamento == "nexi")
                {
                    item.CondPagamento = "RDFT_MPS";
                    item.ModelloContabile = "FESP_MPS";
                }

            }
            // CONDPAGAMENTO       RDFT - RDFT_MPS
            // MODELLO CONTABILE - FESP - FESP_MPS"


            ConnessioneSql sql = new ConnessioneSql(Properties.Settings.Default.MagoConnection);
            sql.ExecuteSql("DELETE FROM DBO.LI_DatiDaImportare");



            DataTable dt = tabellaLIs.ListToDataTable();
            SqlConnection connection = new SqlConnection(Properties.Settings.Default.MagoConnection);
            connection.Open();


            for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow r = dt.Rows[i];
                    string st = "";
                    st += "INSERT INTO LI_DatiDaImportare ";
                    st += "(";
                    st += " saledocid";
                    st += " ,RagioneSociale";

                    st += ",CodiceCliente";
                    st += ",Indirizzo";
                    st += ",Cap";
                    st += ",Localita";
                    st += ",Provincia";
                    st += ",Stato";
                    st += ",CodiceFiscale";
                    st += ",PartitaIva";
                    st += ",DateOfBirth";
                    st += ",CityOfBirth";
                    st += ",Numero";
                    st += ",Data";
                    st += ",Qta";
                    st += ",Imponibile";
                    st += ",Imposta";
                    st += ",ImportoIvato";
                    st += ",Totale";
                    st += ",Anno";
                    st += ",PercentualeIva";
                    st += ",DescrizioneRiga";
                    st += ",CondPagamento";   // 40  - CODICE CONDIZIONE PAGAMENTO DECISA DAL CLIENTE (MICHELA)
                    st += ",ModelloContabile";// FEI - CREATA DA CONTABILITà DEL CLIENTE (MICHELA)
                    st += ",ServiceOffset";   // 40010001 - CONTROPARTITA CHE VIENE COMUNQUE DECISA DAL CLIENTE (MICHELA)
                    st += ",NaturalPerson";
                st += ",CountryCode";
                st += ",Name";
                st += ",LastName";
                st += ",IPACODE";
                st += ")";
                    st += " VALUES (@ID,@A,@B,@C,@D,@E,@F,@G,@H,@I,@DN,@LN,@J,@K,@L,@M,@N,@O,@P,@Q,@R,@S,@T,@U,@V,@a5,@CC,@n1,@n2,@IPA)";

                    SqlCommand cmdagg = new SqlCommand(st, connection);
                    cmdagg.Parameters.AddWithValue("ID", r["saledocid"]);
                    cmdagg.Parameters.AddWithValue("A", GetMaxChars((string)r["RagioneSociale"], 64).ToUpper());
                    cmdagg.Parameters.AddWithValue("B", GetMaxChars((string)r["CodiceCliente"], 64).ToUpper());
                    cmdagg.Parameters.AddWithValue("C", GetMaxChars((string)r["Indirizzo"], 128).ToUpper());
                    cmdagg.Parameters.AddWithValue("D", GetMaxChars((string)r["Cap"], 8).ToUpper());
                    cmdagg.Parameters.AddWithValue("E", GetMaxChars((string)r["Localita"], 32).ToUpper());
                    cmdagg.Parameters.AddWithValue("F", GetMaxChars(string.Concat((r["Provincia"] as string), "    "), 2).ToUpper());
                    cmdagg.Parameters.AddWithValue("G", GetMaxChars((string)r["Stato"], 64).ToUpper());
                    cmdagg.Parameters.AddWithValue("H", GetMaxChars((string)r["CodiceFiscale"], 20).ToUpper());
                    cmdagg.Parameters.AddWithValue("I", GetMaxChars((string)r["PartitaIva"], 20).ToUpper());
                    cmdagg.Parameters.AddWithValue("DN", ((DateTime)r["DateOfBirth"]));
                    cmdagg.Parameters.AddWithValue("LN", GetMaxChars("--", 64));
                    cmdagg.Parameters.AddWithValue("J", ((string)r["Numero"]).ToString().PadLeft(9, '0'));
                    cmdagg.Parameters.AddWithValue("K", (DateTime)r["Data"]);
                    cmdagg.Parameters.AddWithValue("L", 1);
                    cmdagg.Parameters.AddWithValue("M", r["Imponibile"]);
                    cmdagg.Parameters.AddWithValue("N", r["Imposta"]);
                    cmdagg.Parameters.AddWithValue("O", r["ImportoIvato"]);
                    cmdagg.Parameters.AddWithValue("P", r["Totale"]);
                    cmdagg.Parameters.AddWithValue("Q", (int)r["Anno"]);
                    cmdagg.Parameters.AddWithValue("R", 22);
                    cmdagg.Parameters.AddWithValue("S", (r["DescrizioneRiga"] as string).PadRight(130).Substring(0, 128));
                    cmdagg.Parameters.AddWithValue("T", r["CondPagamento"]);
                    cmdagg.Parameters.AddWithValue("U", r["ModelloContabile"]);
                    cmdagg.Parameters.AddWithValue("V", r["ServiceOffset"]);
                    cmdagg.Parameters.AddWithValue("a5", r["NaturalPerson"]);
                cmdagg.Parameters.AddWithValue("CC", GetMaxChars((string)r["Stato"], 4).ToUpper());
                cmdagg.Parameters.AddWithValue("n1", GetMaxChars((string)r["Name"], 32).ToUpper());
                cmdagg.Parameters.AddWithValue("n2", GetMaxChars((string)r["LastName"], 32).ToUpper());
                cmdagg.Parameters.AddWithValue("IPA", GetMaxChars((string)r["IPACODE"], 7).ToUpper());
                cmdagg.ExecuteNonQuery();
                }

        }
        static string GetMaxChars(string stringa, int lenght)
        {
            if (stringa.Length > lenght)
            {
                return stringa.Substring(0, lenght);
            }
            else
            {
                return stringa;
            }
        }

        static void BulkCopy(DataTable dt, string tableName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Properties.Settings.Default.MagoConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand() { Connection= connection, CommandText = "SELECT * FROM LI_DATIDAIMPORTARE" };
                    SqlDataAdapter dta = new SqlDataAdapter();
                    dta.SelectCommand = cmd;
                    DataTable filler = new DataTable();
                    dta.Fill(filler);

                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {
                        WriteToFile(string.Format("Mapping tabella {0}\n\r", tableName));
                        int indice = 0;
                        foreach (DataColumn c in dt.Columns)
                        {
                            int indiceF = 0;
                            foreach (DataColumn colfiller in filler.Columns)
                            {
                                if (c.ColumnName == colfiller.ColumnName)
                                {
                                    bulkCopy.ColumnMappings.Add(indice, indiceF);
                                }
                                indiceF++;
                            }
                            indice++;
                        }

                        bulkCopy.DestinationTableName = tableName;
                        try
                        {
                            bulkCopy.WriteToServer(dt);
                            WriteToFile(string.Format("Invio {0} eseguito correttamente\n\r", tableName));
                        }
                        catch (Exception ex)
                        {
                            WriteToFile(string.Format("Eccezione {0} BulkCopy {1}\n\r", tableName, ex.Message));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WriteToFile(string.Format("Eccezione {0} BulkCopy {1}\n\r", tableName, ex.Message));
            }
        }

        static void WriteToFile(string Message)
        {

            Message = DateTime.Now.ToString() + "\n\r" + Message;
            string path = AppDomain.CurrentDomain.BaseDirectory + "\\Logs";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\ServiceLog_" + DateTime.Now.Date.ToShortDateString().Replace('/', '_') + ".txt";
            if (!File.Exists(filepath))
            {
                // Create a file to write to.   
                using (StreamWriter sw = File.CreateText(filepath))
                {
                    sw.WriteLine(Message);
                }
            }
            else
            {
                using (StreamWriter sw = File.AppendText(filepath))
                {
                    sw.WriteLine(Message);
                }
            }
        }
    }
}
