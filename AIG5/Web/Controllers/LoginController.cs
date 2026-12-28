using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Web.Data;
using Web.Entites;
using Web.Models;

namespace Web.Controllers;
    

[Authorize]
public class LoginController : Controller
{
    readonly private MyDbContext _MyDbContext;
    public LoginController(MyDbContext db)
    {
        _MyDbContext = db;
    }

        [HttpGet]
    [AllowAnonymous]

    public IActionResult  Index()
        {

            return View();
        }


        [HttpPost]
    [AllowAnonymous]

    public IActionResult Index(LoginViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = _MyDbContext.Users.Where(a => a.Login == model.Login
                            && a.PassWord ==  model.Password).FirstOrDefault();

            if (result is null)
                return View();
            else
            {
                
                
                var claims = new[]
                   {
                    new Claim(ClaimTypes.NameIdentifier, result.Id.ToString()),
                    new Claim(ClaimTypes.Name, result.FirstName),
                    new Claim(ClaimTypes.Email, result.Login)
                    };

                var principal = new ClaimsPrincipal(
            new ClaimsIdentity(claims, 
            CookieAuthenticationDefaults.AuthenticationScheme));

                HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme, principal);


                return RedirectToAction("Index", "Chat");
            }
              
        }
        return View();

    }

        [HttpGet]
    [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
    [AllowAnonymous]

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

