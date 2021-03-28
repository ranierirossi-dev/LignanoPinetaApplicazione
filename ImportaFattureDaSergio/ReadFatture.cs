using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ImportaFattureDaSergio
{
    public class ReadFatture
    {
        public async Task<string> GetFatture()
        {
            HttpResponseMessage response;
            using (var client = new HttpClient())
            {
                KeyValuePair<string, string> utente = new KeyValuePair<string, string>("utente", Properties.Settings.Default.utente);
                KeyValuePair<string, string> chiave = new KeyValuePair<string, string>("chiave", Properties.Settings.Default.chiave);
                KeyValuePair<string, string> numerofattura = new KeyValuePair<string, string>("numerofattura", Properties.Settings.Default.numerofattura);
                var parametri = new List<KeyValuePair<string, string>> { utente, chiave, numerofattura };
                //response = await client.GetAsync(
                //    ConfigurationManager.AppSettings["urlRevolution"] + @"rates" + @"&" + new StringContent(j, Encoding.UTF8, "application/json"));
                response = await client.PostAsync(Properties.Settings.Default.urlServizio, new FormUrlEncodedContent(parametri));

                string json = response.Content.ReadAsStringAsync().Result;

                return json;
            }
        }

    }
}
