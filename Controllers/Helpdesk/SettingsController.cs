using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.Helpdesk {
    [Route("helpdesk/settings")]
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
            return View("~/Views/Helpdesk/Settings/Index.cshtml");
        }

        /*
         * Work Category Settings Begin
         * */

        [HttpGet("work-category-list")]
        public async Task<IActionResult> workCategory() {
            return View("~/Views/Helpdesk/Settings/WorkCategory/Index.cshtml");
        }

        [HttpGet("work-category-list/{id}")]
        public async Task<IActionResult> workCategoryDetail(int id) {
            return View("~/Views/Helpdesk/Settings/WorkCategory/Detail.cshtml");
        }

        [HttpGet("work-category-list/edit/{id}")]
        public async Task<IActionResult> workCategoryEdit(int id) {
            return View("~/Views/Helpdesk/Settings/WorkCategory/Edit.cshtml");
        }

        [HttpGet("work-category-list/add")]
        public async Task<IActionResult> workCategoryAdd() {
            return View("~/Views/Helpdesk/Settings/WorkCategory/Add.cshtml");
        }

        /*
         * Work Category Settings End
         * */


        /*
         * Other Category Settings Begin
         * */

        [HttpGet("other-category-list")]
        public async Task<IActionResult> otherCategory() {
            return View("~/Views/Helpdesk/Settings/OtherCategory/Index.cshtml");
        }

        [HttpGet("other-category-list/add")]
        public async Task<IActionResult> otherCategoryAdd() {
            return View("~/Views/Helpdesk/Settings/OtherCategory/Add.cshtml");
        }

        [HttpGet("other-category-list/{id}")]
        public async Task<IActionResult> otherCategoryDetail() {
            return View("~/Views/Helpdesk/Settings/OtherCategory/Detail.cshtml");
        }

        [HttpGet("other-category-list/edit/{id}")]
        public async Task<IActionResult> otherCategoryEdit(int id) {
            return View("~/Views/Helpdesk/Settings/OtherCategory/Edit.cshtml");
        }

        /*
         * Other Category Settings End
         * */




        /*
         * Other Category 2 Settings Begin
         * */
        [HttpGet("other-category-2-list")]
        public async Task<IActionResult> otherCategory2() {
            return View("~/Views/Helpdesk/Settings/OtherCategory2/Index.cshtml");
        }

        [HttpGet("other-category-2-list/add")]
        public async Task<IActionResult> otherCategoryAdd2() {
            return View("~/Views/Helpdesk/Settings/OtherCategory2/Add.cshtml");
        }

        [HttpGet("other-category-list/{id}")]
        public async Task<IActionResult> otherCategoryDetail2() {
            return View("~/Views/Helpdesk/Settings/OtherCategory2/Detail.cshtml");
        }

        [HttpGet("other-category-2-list/edit/{id}")]
        public async Task<IActionResult> otherCategoryEdit2(int id) {
            return View("~/Views/Helpdesk/Settings/OtherCategory2/Edit.cshtml");
        }

        /*
         * Person in Charge Settings Begin
         * */

        [HttpGet("person-in-charge-list")]
        public async Task<IActionResult> personInCharge() {
            return View("~/Views/Helpdesk/Settings/PersonInCharge/Index.cshtml");
        }

        [HttpGet("person-in-charge-list/add")]
        public async Task<IActionResult> personInChargeAdd() {
            return View("~/Views/Helpdesk/Settings/PersonInCharge/Add.cshtml");
        }

        [HttpGet("person-in-charge-list/{id}")]
        public async Task<IActionResult> personInChargeDetail(int id) {
            return View("~/Views/Helpdesk/Settings/PersonInCharge/Detail.cshtml");
        }

        [HttpGet("person-in-charge-list/edit/${id}")]
        public async Task<IActionResult> personInChargeEdit(int id) {
            return View("~/Views/Helpdesk/Settings/PersonInCharge/Edit.cshtml");
        }

        /*
         * Person in Charge Settings End
         * */


        /*
         * Important Checklist Settings Begin
         * */

        [HttpGet("important-checklist-list")]
        public async Task<IActionResult> importantChecklist() {
            return View("~/Views/Helpdesk/Settings/ImportantChecklist/Index.cshtml");
        }

        [HttpGet("important-checklist-list/add")]
        public async Task<IActionResult> importantChecklistAdd() {
            return View("~/Views/Helpdesk/Settings/ImportantChecklist/Add.cshtml");
        }

        [HttpGet("important-checklist-list/{id}")]
        public async Task<IActionResult> importantChecklistDetail(int id) {
            return View("~/Views/Helpdesk/Settings/ImportantChecklist/Aetail.cshtml");
        }

        [HttpGet("important-checklist-list/edit/{id}")]
        public async Task<IActionResult> importantChecklistEdit(int id) {
            return View("~/Views/Helpdesk/Settings/ImportantChecklist/Edit.cshtml");
        }

        /*
         * Important Checklist Settings End
         * */


        /*
         * Priority Level Management Settings Begin
         * */

        [HttpGet("priority-level-management")]
        public async Task<IActionResult> priorityLevel() {
            return View("~/Views/Helpdesk/Settings/PriorityLevel/Index.cshtml");
        }

        [HttpGet("priority-level-management/add")]
        public async Task<IActionResult> priorityLevelAdd() {
            return View("~/Views/Helpdesk/Settings/PriorityLevel/Add.cshtml");
        }

        [HttpGet("priority-level-management/{id}")]
        public async Task<IActionResult> priorityLevelDetail(int id) {
            return View("~/Views/Helpdesk/Settings/PriorityLevel/Detail.cshtml");
        }

        [HttpGet("priority-level-management/edit/{id}")]
        public async Task<IActionResult> priorityLevelEdit(int id) {
            return View("~/Views/Helpdesk/Settings/PriorityLevel/Edit.cshtml");
        }

        /*
         * Important Checklist Settings End
         * */



        /*
         * Related Document Label Settings Begin
         * */

        [HttpGet("related-document-label")]
        public async Task<IActionResult> relatedDocumentLabel() {
            return View("~/Views/Helpdesk/Settings/RelatedDocumentLabel/Index.cshtml");
        }

        [HttpGet("related-document-label/add")]
        public async Task<IActionResult> relatedDocumentLabelAdd() {
            return View("~/Views/Helpdesk/Settings/RelatedDocumentLabel/Add.cshtml");
        }

        [HttpGet("related-document-label/{id}")]
        public async Task<IActionResult> relatedDocumentLabelDetail(int id) {
            return View("~/Views/Helpdesk/Settings/RelatedDocumentLabel/Detail.cshtml");
        }

        [HttpGet("related-document-label/edit/{id}")]
        public async Task<IActionResult> relatedDocumentLabelEdit(int id) {
            return View("~/Views/Helpdesk/Settings/RelatedDocumentLabel/Edit.cshtml");
        }

        /*
         * Related Document Label Settings End
         * */


        /*
         * Related Document Label Settings Begin
         * */

        [HttpGet("email-distribution")]
        public async Task<IActionResult> emailDistribution() {
            return View("~/Views/Helpdesk/Settings/EmailDistribution/Index.cshtml");
        }

        [HttpGet("email-distribution/setup/{id}")]
        public async Task<IActionResult> emailDistributionSetup(int id) {
            return View("~/Views/Helpdesk/Settings/EmailDistribution/Setup.cshtml");
        }

        [HttpGet("email-distribution/{id}")]
        public async Task<IActionResult> emailDistributionDetail(int id) {
            return View("~/Views/Helpdesk/Settings/EmailDistribution/Detail.cshtml");
        }

        [HttpGet("email-distribution/edit/{id}")]
        public async Task<IActionResult> emailDistributionEdit(int id) {
            return View("~/Views/Helpdesk/Settings/EmailDistribution/Edit.cshtml");
        }

        /*
         * Related Document Label Settings End
         * */


        /*
         * Job Code Group Settings Begin
         * */

        [HttpGet("job-code-group")]
        public async Task<IActionResult> jobCodeGroup() {
            return View("~/Views/Helpdesk/Settings/JobCodeGroup/Index.cshtml");
        }

        [HttpGet("job-code-group/{id}")]
        public async Task<IActionResult> jobCodeGroupDetail(int id) {
            return View("~/Views/Helpdesk/Settings/JobCodeGroup/Detail.cshtml");
        }

        [HttpGet("job-code-group/edit/{id}")]
        public async Task<IActionResult> jobCodeGroupEdit(int id) {
            return View("~/Views/Helpdesk/Settings/JobCodeGroup/Edit.cshtml");
        }

        [HttpGet("job-code-group/add")]
        public async Task<IActionResult> jobCodeGroupAdd() {
            return View("~/Views/Helpdesk/Settings/JobCodeGroup/Add.cshtml");
        }

        /*
         * Job Code Group Settings End
         * */


        /*
         * Material Type Settings Begin
         * */

        [HttpGet("material-type")]
        public async Task<IActionResult> materialType() {
            return View("~/Views/Helpdesk/Settings/MaterialType/Index.cshtml");
        }

        [HttpGet("material-type/{id}")]
        public async Task<IActionResult> materialTypeDetail(int id) {
            return View("~/Views/Helpdesk/Settings/MaterialType/Detail.cshtml");
        }

        [HttpGet("material-type/edit/{id}")]
        public async Task<IActionResult> materialTypeEdit(int id) {
            return View("~/Views/Helpdesk/Settings/MaterialType/Edit.cshtml");
        }

        [HttpGet("material-type/add")]
        public async Task<IActionResult> materialTypeAdd() {
            return View("~/Views/Helpdesk/Settings/MaterialType/Add.cshtml");
        }

        /*
         * Material Type Settings End
         * */


        /*
         * Cost Approver Group Settings Begin
         * */

        [HttpGet("cost-approver-group")]
        public async Task<IActionResult> costApproverGroup() {
            return View("~/Views/Helpdesk/Settings/CostApproverGroup/Index.cshtml");
        }

        [HttpGet("cost-approver-group/{id}")]
        public async Task<IActionResult> costApproverGroupDetail(int id) {
            return View("~/Views/Helpdesk/Settings/CostApproverGroup/Detail.cshtml");
        }

        [HttpGet("cost-approver-group/edit/{id}")]
        public async Task<IActionResult> costApproverGroupEdit(int id) {
            return View("~/Views/Helpdesk/Settings/CostApproverGroup/Edit.cshtml");
        }

        [HttpGet("cost-approver-group/add")]
        public async Task<IActionResult> costApproverGroupAdd() {
            return View("~/Views/Helpdesk/Settings/CostApproverGroup/Add.cshtml");
        }

        /*
         * Cost Approver Group Settings End
         * */
    }
}
