using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.Helpdesk {
    [Route("helpdesk/report")]
    public class ReportController : BaseController {

        private readonly WorkRequest _workRequest;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ReportController(WorkRequest workRequest, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor) // Pass IHttpContextAccessor to the BaseController
        {
            _workRequest = workRequest;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public IActionResult index() {
            return View("~/Views/Helpdesk/Report/Index.cshtml");
        }
    }
}
