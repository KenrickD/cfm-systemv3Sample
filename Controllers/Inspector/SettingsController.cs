using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.Inspector {
    [Route("inspector/settings")]
    public class SettingsController : BaseController {

        private readonly WorkRequest _workRequest;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public SettingsController(WorkRequest workRequest, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor) // Pass IHttpContextAccessor to the BaseController
        {
            _workRequest = workRequest;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public IActionResult index() {
            return View("~/Views/Inspector/Settings/Index.cshtml");
        }

        /*
        * Inspector - Inspection PIC List Settings Begin
        * */
        [HttpGet("inspection-pic")]
        public IActionResult inspectionPIC() {
            return View("~/Views/Inspector/Settings/InspectionPIC/Index.cshtml");
        }

        [HttpGet("inspection-pic/add")]
        public IActionResult inspectionPICAdd() {
            return View("~/Views/Inspector/Settings/InspectionPIC/Add.cshtml");
        }
        /*
        * Inspector - Inspection PIC List Settings End
        * */

        /*
        * Inspector - Inspection Form Question Choice Settings Begin
        * */
        [HttpGet("inspection-form-question-choice")]
        public IActionResult questionChoice() {
            return View("~/Views/Inspector/Settings/InspectionFormQuestionChoice/Index.cshtml");
        }

        [HttpGet("inspection-form-question-choice/add")]
        public IActionResult questionChoiceAdd() {
            return View("~/Views/Inspector/Settings/InspectionFormQuestionChoice/Add.cshtml");
        }

        [HttpGet("inspection-form-question-choice/{id}")]
        public IActionResult questionChoiceDetail(int id) {
            return View("~/Views/Inspector/Settings/InspectionFormQuestionChoice/Detail.cshtml");
        }

        [HttpGet("inspection-form-question-choice/edit/{id}")]
        public IActionResult questionChoiceEdit(int id) {
            return View("~/Views/Inspector/Settings/InspectionFormQuestionChoice/Edit.cshtml");
        }
        /*
        * Inspector - Inspection Form Question Choice Settings End
        * */

        /*
        * Inspector - Inspector Group Settings Begin
        * */
        [HttpGet("inspector-group")]
        public IActionResult inspectionGroup() {
            return View("~/Views/Inspector/Settings/InspectorGroup/Index.cshtml");
        }

        [HttpGet("inspector-group/add")]
        public IActionResult inspectionGroupAdd() {
            return View("~/Views/Inspector/Settings/InspectorGroup/Add.cshtml");
        }

        [HttpGet("inspector-group/{id}")]
        public IActionResult inspectionGroupDetail(int id) {
            return View("~/Views/Inspector/Settings/InspectorGroup/Detail.cshtml");
        }

        [HttpGet("inspector-group/edit/{id}")]
        public IActionResult inspectionGroupEdit(int id) {
            return View("~/Views/Inspector/Settings/InspectorGroup/Edit.cshtml");
        }
        /*
        * Inspector - Inspector Group Settings End
        * */

    }
}
