using Microsoft.AspNetCore.Mvc;

namespace CFMSystem.Controllers.Helpdesk {
    [Route("helpdesk/work-category-relation")]

    public class WorkCategoryRelationController : BaseController {

        private readonly WorkRequest _workRequest;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public WorkCategoryRelationController(WorkRequest workRequest, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor) // Pass IHttpContextAccessor to the BaseController
        {
            _workRequest = workRequest;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public IActionResult index() {
            return View("~/Views/Helpdesk/WorkCategoryRelation/Index.cshtml");
        }

        [HttpGet("add")]
        public async Task<IActionResult> add() {
            return View("~/Views/Helpdesk/WorkCategoryRelation/Add.cshtml");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> detail(int id) {
            return View("~/Views/Helpdesk/WorkCategoryRelation/Detail.cshtml");
        }

        [HttpGet("edit/{id}")]
        public async Task<IActionResult> edit(int id) {
            return View("~/Views/Helpdesk/WorkCategoryRelation/Edit.cshtml");
        }


    }
}
