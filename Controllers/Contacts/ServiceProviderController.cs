using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.Contacts {
    [Route("contacts/service-provider")]

    public class ServiceProviderController : Controller {
        [HttpGet("")]
        public IActionResult Index() {
            return View("~/Views/Contacts/ServiceProvider/Index.cshtml");
        }
    }
}
