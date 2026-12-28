using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    [Authorize]

    public class ParametrageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
