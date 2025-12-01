using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Olympics.Data;

namespace Olympics.Areas.Athletes.Controllers
{
    [Area("Athletes")]
    [Authorize(Roles = Roles.Athlete)]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
