using System.Web.Mvc;
using System.Web.Routing;

namespace InserimentoPrezzi.Models
{
    public class SessionAuthAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session == null || filterContext.HttpContext.Session["Operatore"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Account", action = "Login" }));
                return;
            }
            base.OnActionExecuting(filterContext);
        }
    }
}
