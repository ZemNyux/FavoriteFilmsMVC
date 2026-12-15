using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace FavoriteFilmsMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    public IActionResult SetLanguage(string culture, string? returnUrl = "/")
    {
        var supportedCultures = new[] { "uk", "en", "fr" };
        if (!supportedCultures.Contains(culture))
        {
            culture = "uk";
        }

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true,
                HttpOnly = false,
                SameSite = SameSiteMode.Lax
            });

        if (string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl))
        {
            return RedirectToAction(nameof(Index));
        }

        return LocalRedirect(returnUrl);
    }
}