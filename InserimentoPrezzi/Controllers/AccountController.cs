using System.Configuration;
using System.Web.Mvc;
using InserimentoPrezzi.Data;
using InserimentoPrezzi.Models;

namespace InserimentoPrezzi.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public ActionResult Login()
        {
            if (Session["Operatore"] != null)
                return RedirectToAction("Index", "Prezzi");
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Nominativo) || string.IsNullOrEmpty(model.Password))
            {
                ViewBag.Errore = "Inserire nominativo e password.";
                return View(model);
            }

            string cs = ConfigurationManager.AppSettings["ConnessioneDati"];
            var repo = new OperatoreRepository(cs);
            Operatore op = repo.Login(model.Nominativo.Trim(), model.Password);
            if (op == null)
            {
                ViewBag.Errore = "Credenziali non valide.";
                return View(model);
            }

            Session["Operatore"] = op;
            return RedirectToAction("Index", "Prezzi");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }
    }
}
