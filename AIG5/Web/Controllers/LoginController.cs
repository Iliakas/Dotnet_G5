using Microsoft.AspNetCore.Mvc;
using Web.Models;
using Web.Data;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Net.Http.Headers;
using Web.Entites;

namespace Web.Controllers
{
    public class LoginController : Controller
    {
        readonly private MyDbContext _MyDbContext;
        public LoginController(MyDbContext db)
        {
            _MyDbContext = db;
        }

        [HttpGet]
        public IActionResult  Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = _MyDbContext.Users.Where(a => a.Login == model.Login
                                && a.PassWord ==  model.Password).FirstOrDefault();

                if (result is null)
                    return View();
                else
                    return RedirectToAction("Index", "Chat");
            }
            return View();

        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new User();

                user.LastName = model.LastName;
                user.FirstName = model.FirstName;
                user.Login = model.EMail;
                user.PassWord = model.Password;

                _MyDbContext.Users.Add(user);
                _MyDbContext.SaveChanges();
                return RedirectToAction("Login");

            }

            // TODO : créer l'utilisateur avec ASP.NET Core Identity.
            // Ne jamais enregistrer le mot de passe en clair.
            return View(model);

        }

    }
}
