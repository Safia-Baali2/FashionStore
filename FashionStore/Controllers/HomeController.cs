using FashionStore.Models;
using FashionStore.Models;
using FashionStore.Models.FashionStore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using FashionStore.Models;

namespace FashionStore.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("id")))
        {
            HttpContext.Session.SetString("id", Guid.NewGuid().ToString());
        }

        if (string.IsNullOrEmpty(HttpContext.Session.GetString("username")))
        {
            HttpContext.Session.SetString("username", "guest");
        }

        SetCookies("userName", "guest");
        SetCookies("browserName", Request.Headers["User-Agent"].ToString());

        return View();
    }

    public IActionResult AboutUs()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Login(LoginDetails loginDetails)
    {
        if (!string.IsNullOrWhiteSpace(loginDetails?.Email))
        {
            ViewBag.LoginMessage = $"Logged in as: {loginDetails.Email}";
        }

        return View();
    }
    [HttpGet]
    public IActionResult Signup()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Signup(SignupDetails SignupDetails)
    {
        if (!string.IsNullOrWhiteSpace(SignupDetails?.Email))
        {
            ViewBag.SignUpMessage = $"Account created for: {SignupDetails.Email}";
        }

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }



    public IActionResult SetCookies(string cookieName, string cookieValue)
    {
        CookieOptions options = new CookieOptions
        {
            Expires = DateTime.Now.AddDays(15),
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict
        };

        Response.Cookies.Append(cookieName, cookieValue, options);

        return Ok("Cookies has been set.");
    }

    public IActionResult SetSession(string key, string value)
    {
        HttpContext.Session.SetString(key, value);
        return RedirectToAction("Index");
    }

}