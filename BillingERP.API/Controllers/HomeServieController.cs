using Microsoft.AspNetCore.Mvc;

namespace BillingERP.API.Controllers
{
    public class HomeServieController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
