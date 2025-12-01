using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Olympics.Data;

namespace Olympics.Areas.Users.Controllers
{
    [Area("Users")]
    [Authorize(Roles = Roles.User)]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
