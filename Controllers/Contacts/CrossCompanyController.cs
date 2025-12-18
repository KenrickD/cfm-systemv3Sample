using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.Contacts {
    [Route("contacts/cross-company")]

    public class CrossCompanyController : Controller {
        [HttpGet("")]
        public IActionResult Index() {
            return View("~/Views/Contacts/CrossCompany/Index.cshtml");
        }
    }
}
