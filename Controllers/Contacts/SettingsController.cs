using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.Contacts {
    [Route("contacts/settings")]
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
            return View("~/Views/Contacts/Settings/Index.cshtml");
        }

        /*
        * Company Department Settings Begin
        * */

        [HttpGet("company-department")]
        public IActionResult companyDepartment() {
            return View("~/Views/Contacts/Settings/CompanyDepartment/Index.cshtml");
        }

        [HttpGet("company-department/{id}")]
        public IActionResult companyDepartmentDetail(int id) {
            return View("~/Views/Contacts/Settings/CompanyDepartment/Detail.cshtml");
        }

        [HttpGet("company-department/edit/{id}")]
        public IActionResult companyDepartmentEdit(int id) {
            return View("~/Views/Contacts/Settings/CompanyDepartment/Edit.cshtml");
        }

        [HttpGet("company-department/add")]
        public IActionResult companyDepartmentAdd(int id) {
            return View("~/Views/Contacts/Settings/CompanyDepartment/Add.cshtml");
        }

        /*
        * Company Department Settings End
        * */


        /*
        * Service Provider Department Settings Begin
        * */

        [HttpGet("service-provider-department")]
        public IActionResult serviceProviderDepartment() {
            return View("~/Views/Contacts/Settings/ServiceProviderDepartment/Index.cshtml");
        }

        [HttpGet("service-provider-department/{id}")]
        public IActionResult serviceProviderDepartmentDetail(int id) {
            return View("~/Views/Contacts/Settings/ServiceProviderDepartment/Detail.cshtml");
        }

        [HttpGet("service-provider-department/edit/{id}")]
        public IActionResult serviceProviderDepartmentEdit(int id) {
            return View("~/Views/Contacts/Settings/ServiceProviderDepartment/Edit.cshtml");
        }

        [HttpGet("service-provider-department/add")]
        public IActionResult serviceProviderDepartmentAdd(int id) {
            return View("~/Views/Contacts/Settings/ServiceProviderDepartment/Add.cshtml");
        }

        /*
        * Service Provider Department Settings Begin
        * */
    }
}
