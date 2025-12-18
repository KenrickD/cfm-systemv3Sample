using CFMSystem.Models;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http.HttpResults;

public class WorkRequest {
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly CryptographyHelper _cryptographyHelper;
    private readonly string baseUrl;


    public WorkRequest(HttpClient httpClient, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, CryptographyHelper cryptographyHelper) {
        _httpClient = httpClient;
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
        _cryptographyHelper = cryptographyHelper;
        baseUrl = _configuration["BaseUrl"];
    }
    public async Task<List<WorkRequestResponseModel>> WorkRequestList(WorkRequestBodyModel body) {
        //string baseUrl = _configuration["BaseUrl"];
        var url = $"{baseUrl}/workrequests";

        // Serialize the body
        var jsonBody = JsonConvert.SerializeObject(body);
        var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        var context = _httpContextAccessor.HttpContext;
        string encryptedAccessToken = context.Request.Cookies["token"];

        // Decrypt the access token
        string accessToken = _cryptographyHelper.Decrypt(encryptedAccessToken);
        _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        // Make the API call
        var response = await _httpClient.PostAsync(url, content);

        var responseContent = await response.Content.ReadAsStringAsync();
        //Debug.WriteLine($"KONZ => {responseContent}");
        List<WorkRequestResponseModel> workRequestResponse = JsonConvert.DeserializeObject<List<WorkRequestResponseModel>>(responseContent);

        //Debug.WriteLine($"hayah => {workRequestResponse}");

        return workRequestResponse;
    }

    public async Task<IActionResult> WorkRequestDetail(string idWorkRequest) {
        //var url = $"{baseUrl}/workrequests/{idWorkRequest}?idEmployee={idEmployee}&idActor={idActor}";
        return null;
    }


}
