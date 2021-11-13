using Crud;
using Newtonsoft.Json;
using Revolution4LP.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Revolution4LP.Controllers
{
    public class RevolutionController : Controller
    {

        private static readonly HttpClient client = new HttpClient();


        public ActionResult Index()
        {
            return View();
        }

        private async Task<string> GetTokenAsync()
        {

            TokenRequest myJson = new TokenRequest() { u = ConfigurationManager.AppSettings["user"], p = ConfigurationManager.AppSettings["password"], pId = ConfigurationManager.AppSettings["pid"] };

            HttpResponseMessage response;
            using (var client = new HttpClient())
            {
                response = await client.PostAsync(
                    ConfigurationManager.AppSettings["urlRevolution"] + @"get_token", 
                     new StringContent(JsonConvert.SerializeObject(myJson), Encoding.UTF8, "application/json"));
                
                
                return JsonConvert.DeserializeObject<TokenResponse>(response.Content.ReadAsStringAsync().Result).data.First().token;
            }
            
        }

        public async Task<string> SendOccupazione()
        {
            HttpResponseMessage response;
            string token = await GetTokenAsync();

            ConnessioneSql sql = new ConnessioneSql(ConfigurationManager.AppSettings["ConnessioneDati"]);

            List<datoConData> datos = sql.GetDatasetFromStored("RevolutionEditOcc").Tables[0].DataTableToList<datoConData>();

            var dati = datos.GroupBy(x => x.data);

            List<dayrecord> lista = new List<dayrecord>();
            foreach (var gruppo in dati)
            {
                dayrecord d = new dayrecord();
                d.day = gruppo.Key.ToString("ddMMyyyy");
                d.data = new List<dato>();
                foreach (var item in gruppo)
                {
                    d.data.Add(new dato() { c = item.c, g = item.g, o = item.o, r = item.r, t = item.t });
                }
                lista.Add(d);
            }


            EditOcc myJson = new EditOcc()
            {
                token = token,
                days = lista
            };



            string j = JsonConvert.SerializeObject(myJson);

            using (var client = new HttpClient())
            {
                response = await client.PutAsync(
                    ConfigurationManager.AppSettings["urlRevolution"] + @"edit_occ",
                     new StringContent(j, Encoding.UTF8, "application/json"));

                return response.Content.ReadAsStringAsync().Result;
            }


        }

        public async Task<string> GetTariffe()
        {
            HttpResponseMessage response;
            string token = await GetTokenAsync();

            RatesRequest myJson = new RatesRequest()
            {
                token = token,
                from = DateTime.Today.AddDays(-1).ToString("ddMMyyyy"),
                to = new DateTime(DateTime.Today.Year, 9, 30).ToString("ddMMyyyy")
            };

            string j = JsonConvert.SerializeObject(myJson);

            using (var client = new HttpClient())
            {
                //response = await client.GetAsync(
                //    ConfigurationManager.AppSettings["urlRevolution"] + @"rates" + @"&" + new StringContent(j, Encoding.UTF8, "application/json"));
                response = await client.PostAsync(
                    ConfigurationManager.AppSettings["urlRevolution"] + @"room_rates",
                     new StringContent(j, Encoding.UTF8, "application/json"));


                string json = response.Content.ReadAsStringAsync().Result;
                RateResponse rates = JsonConvert.DeserializeObject<RateResponse>(json);


                List<Rate4Program> lista = new List<Rate4Program>();

                foreach (var dato in rates.data)
                {
                    Rate4Program rate4 = new Rate4Program()
                    {
                        date = new DateTime(int.Parse(dato.date.Substring(4, 4)), int.Parse(dato.date.Substring(2, 2)), int.Parse(dato.date.Substring(0, 2)))
                    };

                    foreach (var giorno in dato.rooms)
                    {
                        if (giorno.code == "7221") rate4.light = giorno.rate;
                        if (giorno.code == "7226") rate4.elite = giorno.rate;
                        if (giorno.code == "7217") rate4.vip = giorno.rate;
                    }

                    lista.Add(rate4);
                }

                List<rateRevenue> revenue = new List<rateRevenue>();

                foreach (Rate4Program rate in lista)
                {
                    revenue.Add(new rateRevenue() { data = rate.date, code = "light", sub = "d", intera = rate.light });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "light", sub = "q", intera = rate.light });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "elite", sub = "d", intera = rate.elite });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "elite", sub = "q", intera = rate.elite });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "vip", sub = "d", intera = rate.vip });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "vip", sub = "q", intera = rate.vip });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "rb", sub = "d", intera = rate.vip + 10 });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "rb", sub = "q", intera = rate.vip + 10 });
                    /////////////////////
                    revenue.Add(new rateRevenue() { data = rate.date, code = "light", sub = "c", intera = rate.light + 1 });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "elite", sub = "c", intera = rate.elite + 1 });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "vip", sub = "c", intera = rate.vip + 1 });

                    revenue.Add(new rateRevenue() { data = rate.date, code = "light", sub = "b", intera = rate.light + 2 });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "elite", sub = "b", intera = rate.elite + 2 });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "vip", sub = "b", intera = rate.vip + 2 });

                    revenue.Add(new rateRevenue() { data = rate.date, code = "light", sub = "a", intera = rate.light + 4 });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "elite", sub = "a", intera = rate.elite + 4 });
                    revenue.Add(new rateRevenue() { data = rate.date, code = "vip", sub = "a", intera = rate.vip + 3 });
                }

                // CICLO NELLA LISTA DELLE TARIFFE E LE SALVO
                // PRIMO GIRO: CERCO SE LA TARIFFA ESISTE GIA'
                ConnessioneSql sql = new ConnessioneSql(ConfigurationManager.AppSettings["ConnessioneDati"]);



                string sqlSelect = "SELECT * FROM LISTINI.REVENUE WHERE DATA = @DATA AND CODE = @CODE AND SUB=@SUB";
                foreach (rateRevenue r in revenue)
                {
                    DataTable dt = sql.GetDataTable(sqlSelect, new List<System.Data.SqlClient.SqlParameter>()
                    { 
                        new System.Data.SqlClient.SqlParameter("DATA",r.data),
                        new System.Data.SqlClient.SqlParameter("CODE", r.code),
                        new System.Data.SqlClient.SqlParameter("SUB", r.sub)
                    });
                    if (dt.Rows.Count > 0)
                    {
                        string sqlUpdate = "UPDATE LISTINI.REVENUE SET INTERA=@INTERA, MEZZA=@MEZZA WHERE DATA=@DATA AND CODE=@CODE AND SUB = @SUB";
                        sql.ExecuteSql(sqlUpdate, new List<System.Data.SqlClient.SqlParameter>()
                        {
                            new System.Data.SqlClient.SqlParameter("INTERA", r.intera),
                            new System.Data.SqlClient.SqlParameter("MEZZA", r.mezza),
                            new System.Data.SqlClient.SqlParameter("DATA",r.data),
                            new System.Data.SqlClient.SqlParameter("CODE", r.code),
                            new System.Data.SqlClient.SqlParameter("SUB", r.sub)
                        });
                    }
                    else
                    {
                        string sqlInsert = "INSERT INTO LISTINI.REVENUE (INTERA,MEZZA,DATA,CODE,SUB) VALUES (@INTERA,@MEZZA,@DATA,@CODE,@SUB)";
                        sql.ExecuteSql(sqlInsert, new List<System.Data.SqlClient.SqlParameter>()
                        {
                            new System.Data.SqlClient.SqlParameter("INTERA", r.intera),
                            new System.Data.SqlClient.SqlParameter("MEZZA", r.mezza),
                            new System.Data.SqlClient.SqlParameter("DATA",r.data),
                            new System.Data.SqlClient.SqlParameter("CODE", r.code),
                            new System.Data.SqlClient.SqlParameter("SUB", r.sub)
                        });
                    }
                }

                string sqlMezza = @"update LISTINI.REVENUE SET MEZZA = INTERA - (INTERA * 25 / 100) WHERE CODE IN ('LIGHT', 'ELITE', 'VIP', 'RB')";
                sql.ExecuteSql(sqlMezza);
                sql.ExecuteSql("UPDATE LISTINI.REVENUE SET MEZZA = FLOOR(MEZZA) WHERE (MEZZA -FLOOR(MEZZA) < 0.50)");
                sql.ExecuteSql("UPDATE LISTINI.REVENUE SET MEZZA = CEILING(MEZZA) WHERE(MEZZA - FLOOR(MEZZA) > 0.50)");


                StringBuilder sb = new StringBuilder();
                
                for (DateTime i = DateTime.Today; i < DateTime.Today.AddMonths(1); i = i.AddDays(1))
                {
                    rateRevenue lighta = revenue.Find(x => x.data == i && x.code == "light" && x.sub == "a");
                    rateRevenue lightb = revenue.Find(x => x.data == i && x.code == "light" && x.sub == "b");
                    rateRevenue lightc = revenue.Find(x => x.data == i && x.code == "light" && x.sub == "c");
                    rateRevenue lightd = revenue.Find(x => x.data == i && x.code == "light" && x.sub == "d");

                    rateRevenue elitea = revenue.Find(x => x.data == i && x.code == "elite" && x.sub == "a");
                    rateRevenue eliteb = revenue.Find(x => x.data == i && x.code == "elite" && x.sub == "b");
                    rateRevenue elitec = revenue.Find(x => x.data == i && x.code == "elite" && x.sub == "c");
                    rateRevenue elited = revenue.Find(x => x.data == i && x.code == "elite" && x.sub == "d");

                    rateRevenue vipa = revenue.Find(x => x.data == i && x.code == "vip" && x.sub == "a");
                    rateRevenue vipb = revenue.Find(x => x.data == i && x.code == "vip" && x.sub == "b");
                    rateRevenue vipc = revenue.Find(x => x.data == i && x.code == "vip" && x.sub == "c");
                    rateRevenue vipd = revenue.Find(x => x.data == i && x.code == "vip" && x.sub == "d");

                    sb.AppendLine($"<h2>{i.ToString("dd/MM/yyyy")}</h2>" + @"<table style=""""width: 100%"""">" +
                     "<tr><td></td><td>LIGHT</td><td>pom</td><td>ELITE</td><td>pom</td><td>VIP</td><td>pom</td><td>ROYAL</td><td>pom</td></tr>" +
                     $"<tr><td>A</td><td>{(lighta.intera).ToString("0.00")}</td><td>{(lighta.mezza).ToString("0.00")}</td><td>{(elitea.intera).ToString("0.00")}</td><td>{(elitea.mezza).ToString("0.00")}</td><td>{(vipa.intera).ToString("0.00")}</td><td>{(vipa.mezza).ToString("0.00")}</td><td>...</td><td>...</td></tr>" +
                     $"<tr><td>B</td><td>{(lightb.intera).ToString("0.00")}</td><td>{(lightb.mezza).ToString("0.00")}</td><td>{(eliteb.intera).ToString("0.00")}</td><td>{(eliteb.mezza).ToString("0.00")}</td><td>{(vipb.intera).ToString("0.00")}</td><td>{(vipb.mezza).ToString("0.00")}</td><td>...</td><td>...</td></tr>" +
                     $"<tr><td>C</td><td>{(lightc.intera).ToString("0.00")}</td><td>{(lightc.mezza).ToString("0.00")}</td><td>{(elitec.intera).ToString("0.00")}</td><td>{(elitec.mezza).ToString("0.00")}</td><td>{(vipc.intera).ToString("0.00")}</td><td>{(vipc.mezza).ToString("0.00")}</td><td>...</td><td>...</td></tr>" +
                     $"<tr><td>D</td><td>{(lightd.intera).ToString("0.00")}</td><td>{(lightd.mezza).ToString("0.00")}</td><td>{(elited.intera).ToString("0.00")}</td><td>{(elited.mezza).ToString("0.00")}</td><td>{(vipd.intera).ToString("0.00")}</td><td>{(vipd.mezza).ToString("0.00")}</td><td>{(vipd.intera + 10).ToString("0.00")}</td><td>...</td></tr>" +
                     
                     
                     "</table>");                                                                                                                                                                                                                                                                                                             
                                                                                                                                                                                                                                                                                                                                             
                }

                //return json;
                return sb.ToString(); 

            }
        }
    }
}