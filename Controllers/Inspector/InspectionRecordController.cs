using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.Inspector {
    [Route("inspector/inspection-record")]
    public class InspectionRecordController : BaseController {

        private readonly WorkRequest _workRequest;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public InspectionRecordController(WorkRequest workRequest, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor) // Pass IHttpContextAccessor to the BaseController
        {
            _workRequest = workRequest;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public IActionResult index() {
            return View("~/Views/Inspector/InspectionRecord/Index.cshtml");
        }

        [HttpGet("{id}")]
        public IActionResult inspectionRecordDetail(int id) {
            return View("~/Views/Inspector/InspectionRecord/Detail.cshtml");
        }

        [HttpGet("edit/{id}")]
        public IActionResult inspectionRecordEdit(int id) {
            return View("~/Views/Inspector/InspectionRecord/Edit.cshtml");
        }

        [HttpGet("add")]
        public IActionResult inspectionFormAdd() {
            return View("~/Views/Inspector/InspectionRecord/Add.cshtml");
        }
    }
}
