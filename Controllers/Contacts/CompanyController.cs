using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.Contacts {
    [Route("contacts/company")]
    public class CompanyController : Controller {
        [HttpGet("")]
        public IActionResult Index() {
            return View("~/Views/Contacts/Company/Index.cshtml");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> detail(int id) {

            ViewBag.Title = "Contact Detail";
            ViewBag.pTitle = "Company Contact List";
            ViewBag.cTitle = "Contact Detail";

            return View("~/Views/Contacts/Detail.cshtml");
        }

        [HttpGet("edit/{id}")]
        public async Task<IActionResult> edit(int id) {

            ViewBag.Title = "Contact Edit";
            ViewBag.pTitle = "Company Contact List";
            ViewBag.cTitle = "Contact Detail";

            return View("~/Views/Contacts/Edit.cshtml");
        }
    }
}
