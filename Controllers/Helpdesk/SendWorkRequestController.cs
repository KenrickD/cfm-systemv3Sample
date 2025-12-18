using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.Helpdesk {
    public class SendWorkRequestController : Controller {
        [Route("/helpdesk/send-work-request")]
        public IActionResult Index() {
            return View("~/Views/Helpdesk/SendWorkRequest/Index.cshtml");
        }
    }
}
