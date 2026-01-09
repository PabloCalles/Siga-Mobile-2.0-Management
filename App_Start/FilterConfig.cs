using System.Web;
using System.Web.Mvc;

namespace Softhouse.SigaMobile.Management
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
