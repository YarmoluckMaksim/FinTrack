using System.Diagnostics;
using FinTrack.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.Web.Controllers
{
    // Úvodní stránka a chybová stránka
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
