using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.Helpdesk {
    [Route("helpdesk/inventory")]
    public class InventoryController : BaseController {

        private readonly WorkRequest _workRequest;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public InventoryController(WorkRequest workRequest, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor) // Pass IHttpContextAccessor to the BaseController
        {
            _workRequest = workRequest;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public IActionResult index() {
            return View("~/Views/Helpdesk/Inventory/Index.cshtml");
        }

        [HttpGet("edit/{id}")]
        public async Task<IActionResult> edit(int id) {
            return View("~/Views/Helpdesk/Inventory/Edit.cshtml");
        }

        [HttpGet("add")]
        public IActionResult add() {
            return View("~/Views/Helpdesk/Inventory/Add.cshtml");
        }
    }
}
