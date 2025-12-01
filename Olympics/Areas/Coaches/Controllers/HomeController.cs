using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Olympics.Data;

namespace Olympics.Areas.Coaches.Controllers
{
    [Area("Coaches")]
    [Authorize(Roles = Roles.Coache)]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
