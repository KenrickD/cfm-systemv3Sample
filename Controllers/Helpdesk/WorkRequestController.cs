using Microsoft.AspNetCore.Mvc;
using CFMSystem.Models;
using CFMSystem.Models.View;
using Newtonsoft.Json;
using System.Diagnostics;

namespace CFMSystem.Controllers.Helpdesk {
    [Route("helpdesk/work-requests")]

    public class WorkRequestController : BaseController {

        private readonly WorkRequest _workRequest;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public WorkRequestController(WorkRequest workRequest, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor) // Pass IHttpContextAccessor to the BaseController
        {
            _workRequest = workRequest;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public async Task<IActionResult> index() {
            // Get the path to the JSON file
            var propertyGroupPath = Path.Combine(_webHostEnvironment.WebRootPath, "dummy", "propertyGroup.json");
            var wrStatusPath = Path.Combine(_webHostEnvironment.WebRootPath, "dummy", "wrStatus.json");

            var requestBody = new WorkRequestBodyModel {
                idClient = 6,
                idActor = 2,
                idEmployee = 178455,
                idStatus = 0,
                fromDate = "",
                toDate = "",
                filterWorkCategory = "",
                filterLocation = "",
                filterStatus = 0
            };

            List<PropertyGroupModel> propertyGroups;
            using (var sr = new StreamReader(propertyGroupPath)) {
                var jsonData = await sr.ReadToEndAsync();
                propertyGroups = JsonConvert.DeserializeObject<List<PropertyGroupModel>>(jsonData);
            }

            List<WRStatusModel> status;
            using (var sr = new StreamReader(wrStatusPath)) {
                var jsonData = await sr.ReadToEndAsync();
                status = JsonConvert.DeserializeObject<List<WRStatusModel>>(jsonData);
            }

            var actionResult = await _workRequest.WorkRequestList(requestBody);

            // Populate the ViewModel
            var viewModel = new WorkRequestViewModel {
                PropertyGroups = propertyGroups,
                Status = status,
                WorkRequest = actionResult
            };
            return View("~/Views/Helpdesk/WorkRequests/Index.cshtml", viewModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> detail(int id) {
            return View("~/Views/Helpdesk/WorkRequests/Detail.cshtml");
        }

        [HttpGet("edit/{id}")]
        public async Task<IActionResult> edit(int id) {
            return View("~/Views/Helpdesk/WorkRequests/Edit.cshtml");
        }

        [HttpGet("add")]
        public async Task<IActionResult> add(int id) {
            return View("~/Views/Helpdesk/WorkRequests/Add.cshtml");
        }
    }
}
