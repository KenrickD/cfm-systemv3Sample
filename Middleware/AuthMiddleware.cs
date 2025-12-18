using Newtonsoft.Json;
using System.Diagnostics;
using System.Net.Http;

public class AuthMiddleware {
    private readonly RequestDelegate _next;
    private readonly CryptographyHelper _cryptographyHelper;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthMiddleware(RequestDelegate next, CryptographyHelper cryptographyHelper, IConfiguration configuration, HttpClient httpClient, IHttpContextAccessor httpContextAccessor) {
        _next = next;
        _cryptographyHelper = cryptographyHelper;
        _configuration = configuration;
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task InvokeAsync(HttpContext context) {

        var hasToken = context.Request.Cookies.TryGetValue("token", out var tokenValue);

        // Log the results
        Debug.WriteLine($"Token exists: {hasToken}");
        Debug.WriteLine($"Token value: {tokenValue}");
        Debug.WriteLine($"Decrypt value: {_cryptographyHelper.Decrypt(tokenValue)}");

        // Check for the token cookie
        if (context.Request.Cookies.TryGetValue("token", out var token)) {

            if (IsValidToken(token)) {
                var decryptedToken = _cryptographyHelper.Decrypt(tokenValue);
                var userInfo = await fetchUserInfoAsync(decryptedToken);

                if (userInfo != null && userInfo.Count > 0) {
                    // Encrypt and save token in a cookie
                    //SaveUserCookie(users[0]);

                    await _next(context);
                    return;
                }

            }
        }

        // Token is missing or invalid, handle unauthorized access
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.Redirect("/authentication/signin");
    }

    private bool IsValidToken(string token) {
        // Implement your token validation logic here. This could include checking the token format, expiration, etc.
        return !string.IsNullOrEmpty(token);
    }

    private async Task<List<UserInfoModel>> fetchUserInfoAsync(string token) {
        try {
            string baseUrl = _configuration["BaseUrl"];
            var url = $"{baseUrl}/user-info";

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync(url);

            // Check response status code
            if (response.IsSuccessStatusCode) {
                var responseContent = await response.Content.ReadAsStringAsync();
                List<UserInfoModel> userInfo = JsonConvert.DeserializeObject<List<UserInfoModel>>(responseContent);
                return userInfo;
            }
            else {
                Debug.WriteLine($"Error: {response.StatusCode}");
            }
        }
        catch (Exception ex) {
            // Log or handle the exception
            Debug.WriteLine($"Error fetching user info: {ex.Message}");
        }

        return null;
    }

    //private void saveUserInfo(UserInfoModel userInfo) {
    //    var context = _httpContextAccessor.HttpContext;
    //    if (context != null) {
    //        // Encrypt the access token
    //        string encryptedAccessToken = _cryptographyHelper.Encrypt(userInfo.accessToken);

    //        var options = new CookieOptions {
    //            HttpOnly = true,
    //            Secure = true,
    //            Expires = DateTime.UtcNow.AddHours(1)
    //        };

    //        context.Response.Cookies.Append("idWebUser", encryptedIdWebUser, options);
    //        context.Response.Cookies.Append("name", $"{signInResponse.name}", options);
    //        context.Response.Cookies.Append("token", encryptedAccessToken, options);
    //    }
    //}
}
