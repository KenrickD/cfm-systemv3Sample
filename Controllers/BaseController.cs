using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class BaseController : Controller {
    private readonly IHttpContextAccessor _httpContextAccessor;

    public BaseController(IHttpContextAccessor httpContextAccessor) {
        _httpContextAccessor = httpContextAccessor;
    }

    public override void OnActionExecuting(ActionExecutingContext filterContext) {
        // Read the cookie using IHttpContextAccessor
        var nameCookie = _httpContextAccessor.HttpContext.Request.Cookies["name"];

        if (!string.IsNullOrEmpty(nameCookie)) {
            Debug.WriteLine("Cookie found: " + nameCookie);
            ViewBag.UserName = nameCookie; // Set the cookie value in ViewBag for use in the layout
        }
        else {
            Debug.WriteLine("Cookie not found");
        }

        base.OnActionExecuting(filterContext); // Call the base method
    }
}
