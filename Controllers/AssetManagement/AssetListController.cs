using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.AssetManagement {
    [Route("preventive-maintenance/exodus")]
    public class AssetListController : BaseController {
        private readonly WorkRequest _workRequest;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AssetListController(WorkRequest workRequest, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor) // Pass IHttpContextAccessor to the BaseController
        {
            _workRequest = workRequest;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public IActionResult index() {
            return View("~/Views/AssetManagement/AssetList/Index.cshtml");
        }
    }
}
