using System.Data.SqlTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

public class ClientApiService {
    private readonly HttpClient _httpClient;
    private readonly CryptographyHelper _cryptographyHelper;
    private readonly IConfiguration _configuration;

    public ClientApiService(HttpClient httpClient, CryptographyHelper cryptographyHelper, IConfiguration configuration) {
        _httpClient = httpClient;
        _cryptographyHelper = cryptographyHelper;
        _configuration = configuration;
    }

    public async Task<bool> ClientListAsync() {
        string baseUrl = _configuration["BaseUrl"];
        var url = $"{baseUrl}/client-permissions";

        try {
            HttpResponseMessage response = await _httpClient.GetAsync(url);

            return true;
        }
        catch (System.Exception) {

            return false;
            throw;
        }
    }
}
