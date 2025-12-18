using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Microsoft.Extensions.Options;
using System.Diagnostics;

public class AuthApiService {
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly CryptographyHelper _cryptographyHelper;
    private readonly IConfiguration _configuration;

    public AuthApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor, CryptographyHelper cryptographyHelper, IConfiguration configuration) {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _cryptographyHelper = cryptographyHelper;
        _configuration = configuration;
    }

    public async Task<bool> SignInAsync(SignInModel model) {
        // var url = "https://cfm-system.com/api/token/cfmcrm";
        string baseUrl = _configuration["BaseUrl"];
        var url = $"{baseUrl}/token/cfmcrm";

        var authHeader = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{model.Username}:{model.Password}"));
        _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authHeader);

        try {
            HttpResponseMessage response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();
            List<SignInResponse> users = JsonConvert.DeserializeObject<List<SignInResponse>>(result);

            if (users != null && users.Count > 0) {
                // Encrypt and save token in a cookie
                SaveUserCookie(users[0]);
                return true;
            }

            return false;
        }
        catch (HttpRequestException ex) {
            Console.WriteLine($"Request error: {ex.Message}");
            return false;
        }
    }

    private void SaveUserCookie(SignInResponse signInResponse) {
        var context = _httpContextAccessor.HttpContext;
        if (context != null) {
            // Encrypt the access token
            string encryptedAccessToken = _cryptographyHelper.Encrypt(signInResponse.accessToken);
            string encryptedIdWebUser = _cryptographyHelper.Encrypt($"{signInResponse.idWebUser}");

            var options = new CookieOptions {
                HttpOnly = true,
                Secure = true,
                Expires = DateTime.UtcNow.AddHours(1)
            };

            context.Response.Cookies.Append("idWebUser", encryptedIdWebUser, options);
            context.Response.Cookies.Append("name", $"{signInResponse.name}", options);
            context.Response.Cookies.Append("token", encryptedAccessToken, options);
        }
    }

    public string GetAccessTokenFromCookie() {
        var context = _httpContextAccessor.HttpContext;
        if (context != null && context.Request.Cookies.ContainsKey("token")) {
            try {
                // Retrieve and decrypt the access token
                string encryptedAccessToken = context.Request.Cookies["token"];
                string decryptedAccessToken = _cryptographyHelper.Decrypt(encryptedAccessToken);
                return decryptedAccessToken;
            }
            catch {
                // Handle decryption failure
                return null;
            }
        }
        return null;
    }
}
