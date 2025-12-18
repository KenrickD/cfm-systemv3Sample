using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.PreventiveMaintenance {
    [Route("preventive-maintenance/settings")]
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
            return View("~/Views/PreventiveMaintenance/Settings/Index.cshtml");
        }

        /*
        * Prevenetive Maintenance Work Category Settings Begin
        * */
        [HttpGet("work-category")]
        public IActionResult workCategory() {
            return View("~/Views/PreventiveMaintenance/Settings/WorkCategory/Index.cshtml");
        }

        [HttpGet("work-category/add")]
        public IActionResult workCategoryAdd() {
            return View("~/Views/PreventiveMaintenance/Settings/WorkCategory/Add.cshtml");
        }

        [HttpGet("work-category/{id}")]
        public IActionResult workCategoryDetail(int id) {
            return View("~/Views/PreventiveMaintenance/Settings/WorkCategory/Detail.cshtml");
        }

        [HttpGet("work-category/edit/{id}")]
        public IActionResult workCategoryEdit(int id) {
            return View("~/Views/PreventiveMaintenance/Settings/WorkCategory/Edit.cshtml");
        }
        /*
        * Prevenetive Maintenance Work Category Settings End
        * */


        /*
        * Prevenetive Maintenance Category Settings Begin
        * */
        [HttpGet("category")]
        public IActionResult category() {
            return View("~/Views/PreventiveMaintenance/Settings/Category/Index.cshtml");
        }

        [HttpGet("category/add")]
        public IActionResult categoryAdd() {
            return View("~/Views/PreventiveMaintenance/Settings/Category/Add.cshtml");
        }

        [HttpGet("category/{id}")]
        public IActionResult categoryDetail(int id) {
            return View("~/Views/PreventiveMaintenance/Settings/Category/Detail.cshtml");
        }

        [HttpGet("category/edit/{id}")]
        public IActionResult categoryEdit(int id) {
            return View("~/Views/PreventiveMaintenance/Settings/Category/Edit.cshtml");
        }
        /*
        * Prevenetive Maintenance Category Settings End
        * */

        /*
        * Prevenetive Maintenance Category Settings Begin
        * */
        [HttpGet("important-checklist")]
        public IActionResult importantChecklist() {
            return View("~/Views/PreventiveMaintenance/Settings/ImportantChecklist/Index.cshtml");
        }

        [HttpGet("important-checklist/add")]
        public IActionResult importantChecklistyAdd() {
            return View("~/Views/PreventiveMaintenance/Settings/ImportantChecklist/Add.cshtml");
        }

        [HttpGet("important-checklist/{id}")]
        public IActionResult importantChecklistDetail(int id) {
            return View("~/Views/PreventiveMaintenance/Settings/ImportantChecklist/Detail.cshtml");
        }

        [HttpGet("important-checklist/edit/{id}")]
        public IActionResult importantChecklistEdit(int id) {
            return View("~/Views/PreventiveMaintenance/Settings/ImportantChecklist/Edit.cshtml");
        }
        /*
        * Prevenetive Maintenance Category Settings End
        * */


        /*
        * Prevenetive Maintenance Related Documents Settings Begin
        * */
        [HttpGet("related-documents")]
        public IActionResult relatedDocuments() {
            return View("~/Views/PreventiveMaintenance/Settings/RelatedDocuments/Index.cshtml");
        }

        [HttpGet("related-documents/add")]
        public IActionResult relatedDocumentsAdd() {
            return View("~/Views/PreventiveMaintenance/Settings/RelatedDocuments/Add.cshtml");
        }

        [HttpGet("related-documents/{id}")]
        public IActionResult relatedDocumentsDetail(int id) {
            return View("~/Views/PreventiveMaintenance/Settings/RelatedDocuments/Detail.cshtml");
        }

        [HttpGet("related-documents/edit/{id}")]
        public IActionResult relatedDocumentsEdit(int id) {
            return View("~/Views/PreventiveMaintenance/Settings/RelatedDocuments/Edit.cshtml");
        }
        /*
        * Prevenetive Maintenance Related Documents Settings End
        * */


        /*
        * Prevenetive Maintenance Email Distribution Settings Begin
        * */
        [HttpGet("email-distribution")]
        public IActionResult emailDistribution() {
            return View("~/Views/PreventiveMaintenance/Settings/EmailDistribution/Index.cshtml");
        }

        [HttpGet("email-distribution/setup/{id}")]
        public IActionResult emailDistributionSetup(int id) {
            return View("~/Views/PreventiveMaintenance/Settings/EmailDistribution/Setup.cshtml");
        }

        [HttpGet("email-distribution/{id}")]
        public IActionResult emailDsitributionDetail(int id) {
            return View("~/Views/PreventiveMaintenance/Settings/EmailDistribution/Detail.cshtml");
        }

        [HttpGet("email-distribution/edit/{id}")]
        public IActionResult emailDistributionEdit(int id) {
            return View("~/Views/PreventiveMaintenance/Settings/EmailDistribution/Edit.cshtml");
        }
        /*
        * Preventive Maintenance Email Distribution Settings End
        * */

    }
}
