using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using InserimentoPrezzi.Data;
using InserimentoPrezzi.Models;

namespace InserimentoPrezzi.Controllers
{
    [SessionAuth]
    public class PrezziController : Controller
    {
        private static string ConnString
        {
            get { return ConfigurationManager.AppSettings["ConnessioneDati"]; }
        }

        [HttpGet]
        public ActionResult Index(string code, string sub)
        {
            string defaultCode = ConfigurationManager.AppSettings["DefaultCode"] ?? string.Empty;
            string defaultSub = ConfigurationManager.AppSettings["DefaultSub"] ?? string.Empty;

            if (string.IsNullOrEmpty(code)) code = defaultCode;
            if (sub == null) sub = defaultSub;

            DateTime dal = ParseDataConfig("SeasonStart");
            DateTime al = ParseDataConfig("SeasonEnd");
            if (al < dal) al = dal;

            var revenueRepo = new RevenueRepository(ConnString);

            var codici = revenueRepo.GetDistinctCodes();
            // Garantisce che il code corrente sia comunque in lista (anche se non in REVENUE)
            if (!string.IsNullOrEmpty(code) && !codici.Contains(code))
            {
                codici.Insert(0, code);
            }
            var pacchetti = codici.Select(c => new Pacchetto { Sigla = c, Descrizione = string.Empty }).ToList();

            var esistenti = revenueRepo.GetByPeriodo(code, sub, dal, al)
                                       .ToDictionary(g => g.Data, g => g);

            var giornate = new List<GiornataPrezzo>();
            for (DateTime d = dal.Date; d <= al.Date; d = d.AddDays(1))
            {
                GiornataPrezzo esistente;
                if (esistenti.TryGetValue(d, out esistente))
                {
                    giornate.Add(esistente);
                }
                else
                {
                    giornate.Add(new GiornataPrezzo { Data = d, Intera = null, Mezza = null });
                }
            }

            var vm = new IndexViewModel
            {
                Pacchetti = pacchetti,
                CodeSelezionato = code,
                SubSelezionato = sub ?? string.Empty,
                SubDisponibili = ParseSubList(),
                Giornate = giornate
            };
            return View(vm);
        }

        [HttpPost]
        public ActionResult Salva(SalvaPrezziRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Code) || request.Righe == null)
            {
                return Json(new { ok = false, message = "Richiesta non valida." });
            }

            var repo = new RevenueRepository(ConnString);
            int salvate = 0;
            foreach (var r in request.Righe)
            {
                if (r.Intera == null && r.Mezza == null) continue;

                DateTime d;
                if (!DateTime.TryParseExact(r.Data, "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                {
                    continue;
                }

                repo.Salva(request.Code, request.Sub, d, r.Intera, r.Mezza);
                salvate++;
            }

            return Json(new { ok = true, salvate = salvate });
        }

        private static DateTime ParseDataConfig(string chiave)
        {
            string v = ConfigurationManager.AppSettings[chiave];
            DateTime d;
            if (DateTime.TryParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                return d;
            if (DateTime.TryParse(v, CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                return d;
            return DateTime.Today;
        }

        private static List<string> ParseSubList()
        {
            string raw = ConfigurationManager.AppSettings["SubList"] ?? string.Empty;
            return raw.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                      .Select(s => s.Trim())
                      .Where(s => s.Length > 0)
                      .ToList();
        }
    }
}
