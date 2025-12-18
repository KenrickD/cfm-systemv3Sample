
using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.PreventiveMaintenance {
    [Route("preventive-maintenance/exodus")]
    public class ExodusController : BaseController {

        private readonly WorkRequest _workRequest;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ExodusController(WorkRequest workRequest, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor) // Pass IHttpContextAccessor to the BaseController
        {
            _workRequest = workRequest;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public IActionResult index() {
            return View("~/Views/PreventiveMaintenance/Exodus/Index.cshtml");
        }
    }
}
