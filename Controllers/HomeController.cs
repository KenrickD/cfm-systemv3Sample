using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CFMSystem.Models;

namespace CFMSystem.Controllers {
    public class HomeController : BaseController {
        private readonly ILogger<HomeController> _logger;
        private readonly AuthApiService _authApiService;

        public HomeController(ILogger<HomeController> logger, AuthApiService authApiService, IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor) // Pass IHttpContextAccessor to the BaseController
        {
            _logger = logger;
            _authApiService = authApiService;
        }
        

        public IActionResult Index() {
            // No need to read the cookie here; it's already done in BaseController
            return View();
        }

        public IActionResult Privacy() {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
