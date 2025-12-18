using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CFMSystem.Controllers {

    [Route("authentication")]
    public class AuthenticationController : Controller {
        private readonly AuthApiService _authApiService;
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthenticationController(AuthApiService authApiService, IHttpContextAccessor httpContextAccessor) {
            _authApiService = authApiService;
            _httpContextAccessor = httpContextAccessor;
        }

        // load sign in page
        [HttpGet("signin")]
        public IActionResult SignIn() {
            return View("signin");
        }

        // hit sign in funtion
        [HttpPost("signin/submit")]
        [EnableCors("AllowSpecificOrigin")]
        public async Task<IActionResult> SignInPost([FromBody] SignInModel model) {
            // Check if the model state is valid
            if (!ModelState.IsValid) {
                return BadRequest(new { message = "Invalid input." }); // Return a bad request if the model is invalid
            }

            try {
                var isAuthenticated = await _authApiService.SignInAsync(model);
                if ((bool)isAuthenticated) {
                    return Ok(new { message = "Login successful!" });
                }
                else {
                    return Unauthorized(new { message = "Sorry, we can't recognize you. Please try again." });
                }
            }
            catch (Exception exception) {
                // Log the exception (use a logging framework)
                return StatusCode(500, new { message = "An unexpected error occurred. Please try again later." });
            }
        }

        [HttpGet("register")]
        public IActionResult Register() {
            return View("register");
        }
    }
}
