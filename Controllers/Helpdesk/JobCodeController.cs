using CFMSystem.Models;
using CFMSystem.Models.View;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;

namespace CFMSystem.Controllers.Helpdesk {
    [Route("helpdesk/job-code")]

    public class JobCodeController : BaseController {

        private readonly WorkRequest _workRequest;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public JobCodeController(WorkRequest workRequest, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor) // Pass IHttpContextAccessor to the BaseController
        {
            _workRequest = workRequest;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public async Task<IActionResult> index() {

            var jobCodeFilterPath = Path.Combine(_webHostEnvironment.WebRootPath, "dummy", "jobcode-filter.json");
            var jobCodeListPath = Path.Combine(_webHostEnvironment.WebRootPath, "dummy", "jobcode.json");

            JobCodeFilterModel jobCodeFilters;
            using (var sr = new StreamReader(jobCodeFilterPath)) {
                var jsonData = await sr.ReadToEndAsync();
                jobCodeFilters = JsonConvert.DeserializeObject<JobCodeFilterModel>(jsonData);
            }

            JobCodeListModel jobCodeList;
            using (var sr = new StreamReader(jobCodeListPath)) {
                var jsonData = await sr.ReadToEndAsync();
                jobCodeList = JsonConvert.DeserializeObject<JobCodeListModel>(jsonData);
            }

            var viewModel = new JobCodeViewModel {
                filter = new List<JobCodeFilterModel> { jobCodeFilters },
                data = new List<JobCodeListModel> { jobCodeList },
            };

            return View("~/Views/Helpdesk/JobCode/Index.cshtml", viewModel);
        }

        [HttpGet("add")]
        public IActionResult add() {
            return View("~/Views/Helpdesk/JobCode/Add.cshtml");
        }

        [HttpGet("edit/{id}")]
        public IActionResult edit(int id) {
            return View("~/Views/Helpdesk/JobCode/Edit.cshtml");
        }

        [HttpGet("{id}")]
        public IActionResult detail(int id) {
            return View("~/Views/Helpdesk/JobCode/Detail.cshtml");
        }
    }
}
