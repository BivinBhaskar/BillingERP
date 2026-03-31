using Microsoft.AspNetCore.Mvc;

namespace BillingERP.Presentation.API.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
