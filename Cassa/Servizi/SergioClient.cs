using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Crud;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Repository.Anagrafiche;

namespace Cassa.Servizi
{
    /// <summary>
    /// Sincronizza un Nominativo verso l'endpoint /api/addcustomer di Sergio.
    /// Codice di comunicazione mutuato da ExportClientiSergio. Tutte le operazioni vengono
    /// loggate (anche skip e fallimenti) su LogSergio.
    /// </summary>
    public static class SergioClient
    {
        private static readonly Regex EmailRegex = new Regex(
            @"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly object _initLock = new object();
        private static bool _tlsInitDone;

        private static void EnsureTls()
        {
            if (_tlsInitDone) return;
            lock (_initLock)
            {
                if (_tlsInitDone) return;
                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                _tlsInitDone = true;
            }
        }

        public static void SyncNominativo(Nominativo n, string operazione, ConnessioneSql connPwd)
        {
            if (n == null)
            {
                LogSergio.Scrivi("ENTER op=? n=NULL SKIP");
                return;
            }
            string op = string.IsNullOrEmpty(operazione) ? "?" : operazione.ToUpperInvariant();
            LogSergio.Scrivi("ENTER op=" + op + " id=" + n.ID
                + " cognome='" + (n.Cognome ?? "") + "'"
                + " nome='" + (n.Nome ?? "") + "'"
                + " email1='" + (n.Email1 ?? "") + "'");

            string baseUrl = (ConfigurationManager.AppSettings["Sergio:BaseUrl"] ?? "").TrimEnd('/');
            string path    = ConfigurationManager.AppSettings["Sergio:Path"] ?? "/api/addcustomer";
            string utente  = ConfigurationManager.AppSettings["Sergio:Utente"] ?? "";
            string chiave  = ConfigurationManager.AppSettings["Sergio:Chiave"] ?? "";
            int timeoutSec = ParseIntOrDefault(ConfigurationManager.AppSettings["Sergio:TimeoutSec"], 30);
            string defNazione = (ConfigurationManager.AppSettings["Default:Nazione"] ?? "IT").Trim();
            string defLingua  = (ConfigurationManager.AppSettings["Default:Lingua"] ?? "IT").Trim();

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                LogSergio.Scrivi(op + " id=" + n.ID + " SKIP: Sergio:BaseUrl mancante");
                return;
            }
            if (string.IsNullOrWhiteSpace(utente) || string.IsNullOrWhiteSpace(chiave))
            {
                LogSergio.Scrivi(op + " id=" + n.ID + " SKIP: credenziali (Utente/Chiave) mancanti");
                return;
            }

            string email = (n.Email1 ?? "").Trim();
            if (n.ID <= 0)
            {
                LogSergio.Scrivi(op + " id=" + n.ID + " SKIP: id non valido");
                return;
            }
            if (string.IsNullOrEmpty(email) || !EmailRegex.IsMatch(email))
            {
                LogSergio.Scrivi(op + " id=" + n.ID + " SKIP: email non valida (" + (string.IsNullOrEmpty(email) ? "<vuota>" : email) + ")");
                return;
            }

            string nazione = string.IsNullOrEmpty(n.Stato) ? defNazione : n.Stato;
            string lingua = defLingua;
            string provincia = NormalizzaSigla(n.Provincia, 2);
            nazione = NormalizzaSigla(nazione, 2);
            lingua = NormalizzaSigla(lingua, 2);

            string dataNascita = "";
            if (n.DataNascita.Year >= 1900)
                dataNascita = n.DataNascita.ToString("yyyy-MM-dd");

            var user = new JObject
            {
                ["id"]              = n.ID,
                ["parent_id"]       = 0,
                ["ord"]             = 0,
                ["tipologia"]       = "PR",
                ["nome"]            = n.Nome ?? "",
                ["cognome"]         = n.Cognome ?? "",
                ["ragione_sociale"] = "",
                ["email"]           = email,
                ["indirizzo"]       = n.Indirizzo ?? "",
                ["cap"]             = n.Cap ?? "",
                ["citta"]           = n.Localita ?? "",
                ["provincia"]       = provincia ?? "",
                ["nazione"]         = nazione ?? "",
                ["genere"]          = "",
                ["telefono"]        = string.IsNullOrEmpty(n.Telefono) ? (n.Cellulare ?? "") : n.Telefono,
                ["codice_fiscale"]  = n.CodiceFiscale ?? "",
                ["data_nascita"]    = dataNascita,
                ["comune_nascita"]  = n.LocalitaNascita ?? "",
                ["luogo_nascita"]   = "",
                ["lingua"]          = lingua ?? ""
            };

            var body = new JObject
            {
                ["utente"] = utente,
                ["chiave"] = chiave,
                ["user"]   = user
            };

            string json = body.ToString(Formatting.None);
            string url = baseUrl + path;

            string jsonLog = MascheraChiave(json, chiave);
            LogSergio.Scrivi(op + " id=" + n.ID + " email=" + email
                + " POST " + url
                + " payload=" + Tronca(jsonLog, 1000));

            EnsureTls();

            try
            {
                Task.Run(async () =>
                {
                    using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(timeoutSec) })
                    using (var content = new StringContent(json, new UTF8Encoding(false)))
                    {
                        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                        using (var resp = await http.PostAsync(url, content).ConfigureAwait(false))
                        {
                            string respBody = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                            int? codice = TryEstraiCodice(respBody);
                            string messaggio = TryEstraiCampo(respBody, "messaggio");

                            LogSergio.Scrivi(op + " id=" + n.ID + " email=" + email
                                + " HTTP " + (int)resp.StatusCode + " " + resp.ReasonPhrase
                                + " body=" + Tronca(respBody, 500));

                            if (!resp.IsSuccessStatusCode)
                            {
                                LogSergio.Scrivi(op + " id=" + n.ID + " email=" + email
                                    + " ESITO=KO_HTTP");
                            }
                            else if (codice == 0)
                            {
                                string pwdHashRemoto = TryEstraiPwdDaDati(respBody);
                                if (!string.IsNullOrEmpty(pwdHashRemoto))
                                {
                                    int rows = AggiornaPwdHashSafe(connPwd, n.ID, pwdHashRemoto);
                                    LogSergio.Scrivi(op + " id=" + n.ID + " email=" + email
                                        + " ESITO=OK (codice=0) PWD aggiornata su " + rows + " righe");
                                }
                                else
                                {
                                    LogSergio.Scrivi(op + " id=" + n.ID + " email=" + email
                                        + " ESITO=OK (codice=0) PWD assente nella risposta");
                                }
                            }
                            else if (codice == 1)
                            {
                                LogSergio.Scrivi(op + " id=" + n.ID + " email=" + email
                                    + " ESITO=KO credenziali errate (codice=1) messaggio='" + messaggio + "'");
                            }
                            else
                            {
                                LogSergio.Scrivi(op + " id=" + n.ID + " email=" + email
                                    + " ESITO=KO codice=" + codice + " messaggio='" + messaggio + "'");
                            }
                        }
                    }
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                LogSergio.Scrivi(op + " id=" + n.ID + " email=" + email + " ECCEZIONE: " + ex.Message);
            }
        }

        private static string MascheraChiave(string json, string chiave)
        {
            if (string.IsNullOrEmpty(json) || string.IsNullOrEmpty(chiave)) return json;
            return json.Replace(chiave, "***");
        }

        private static int AggiornaPwdHashSafe(ConnessioneSql conn, int id, string pwdHash)
        {
            if (conn == null || string.IsNullOrEmpty(pwdHash)) return 0;
            try
            {
                const string sql = @"UPDATE [Anagrafiche].[Nominativi]
                                     SET PWD_HASH = @pwd
                                     WHERE ID = @id";
                var lp = new List<SqlParameter>
                {
                    new SqlParameter("pwd", pwdHash),
                    new SqlParameter("id", id)
                };
                return conn.ExecuteSql(sql, lp);
            }
            catch (Exception ex)
            {
                LogSergio.Scrivi("UPDATE PWD_HASH id=" + id + " fallito: " + ex.Message);
                return 0;
            }
        }

        private static int? TryEstraiCodice(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return null;
            try
            {
                var jo = JObject.Parse(body);
                var t = jo["codice"];
                if (t == null || t.Type == JTokenType.Null) return null;
                return Convert.ToInt32((int)t);
            }
            catch { return null; }
        }

        private static string TryEstraiCampo(string body, string nome)
        {
            if (string.IsNullOrWhiteSpace(body)) return "";
            try
            {
                var jo = JObject.Parse(body);
                var t = jo[nome];
                return t == null || t.Type == JTokenType.Null ? "" : t.ToString();
            }
            catch { return ""; }
        }

        private static string TryEstraiPwdDaDati(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return null;
            try
            {
                var jo = JObject.Parse(body);
                var dati = jo["dati"] as JObject;
                if (dati == null) return null;
                var t = dati["pwd"];
                if (t == null || t.Type == JTokenType.Null) return null;
                string s = t.ToString().Trim();
                return s.Length == 0 ? null : s;
            }
            catch { return null; }
        }

        private static string NormalizzaSigla(string raw, int len)
        {
            if (string.IsNullOrEmpty(raw)) return raw;
            string s = raw.Trim().ToUpperInvariant();
            if (s.Length > len) s = s.Substring(0, len);
            return s;
        }

        private static int ParseIntOrDefault(string raw, int def)
        {
            int v;
            return int.TryParse(raw, out v) ? v : def;
        }

        private static string Tronca(string s, int max)
        {
            if (s == null) return "";
            return s.Length <= max ? s : s.Substring(0, max) + "...";
        }
    }
}
