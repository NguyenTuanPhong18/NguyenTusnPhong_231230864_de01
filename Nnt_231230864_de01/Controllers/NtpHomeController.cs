using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Nnt_231230864_de01.Models;

namespace Nnt_231230864_de01.Controllers
{
    public class NtpHomeController : Controller
    {
        private readonly ILogger<NtpHomeController> _logger;

        public NtpHomeController(ILogger<NtpHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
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
    }
}
