using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.Inspector {
    [Route("inspector/inspection-form")]
    public class InspectionFormController : BaseController {

        private readonly WorkRequest _workRequest;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public InspectionFormController(WorkRequest workRequest, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor) // Pass IHttpContextAccessor to the BaseController
        {
            _workRequest = workRequest;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public IActionResult index() {
            return View("~/Views/Inspector/InspectionForm/Index.cshtml");
        }

        [HttpGet("{id}")]
        public IActionResult inspectionFormDetail(int id) {
            return View("~/Views/Inspector/InspectionForm/Detail.cshtml");
        }

        [HttpGet("edit/{id}")]
        public IActionResult inspectionFormEdit(int id) {
            return View("~/Views/Inspector/InspectionForm/Edit.cshtml");
        }

        [HttpGet("add")]
        public IActionResult inspectionFormAdd() {
            return View("~/Views/Inspector/InspectionForm/Add.cshtml");
        }
    }
}
