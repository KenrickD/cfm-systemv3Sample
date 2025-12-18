
using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.PreventiveMaintenance {
    [Route("preventive-maintenance/ppm-doc-download")]
    public class PPMDocDownloadController : BaseController {

        private readonly WorkRequest _workRequest;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public PPMDocDownloadController(WorkRequest workRequest, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor) // Pass IHttpContextAccessor to the BaseController
        {
            _workRequest = workRequest;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public IActionResult index() {
            return View("~/Views/PreventiveMaintenance/PPMDocDownload/Index.cshtml");
        }
    }
}
