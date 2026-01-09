using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Softhouse.SigaMobile.Management
{
    public class SessionTimeoutAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            HttpContext ctx = HttpContext.Current;
            if (HttpContext.Current.Session["_user"] == null)
            {
                filterContext.Result = new RedirectResult("~/Logueo");
                return;
            }
            base.OnActionExecuting(filterContext);
        }
    }
}