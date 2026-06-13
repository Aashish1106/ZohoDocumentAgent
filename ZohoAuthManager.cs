using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

public class ZohoAuthManager
{
    private readonly HttpClient _httpClient;
    private readonly string _clientId;
    private readonly string _clientSecret;
    private readonly string _refreshToken;
    private string _accessToken;
    private DateTime _tokenExpiry;

    public ZohoAuthManager(HttpClient httpClient, string clientId, string clientSecret, string refreshToken)
    {
        _httpClient = httpClient;
        _clientId = clientId;
        _clientSecret = clientSecret;
        _refreshToken = refreshToken;
    }

    public async Task<string> GetAccessTokenAsync()
    {
        // Return existing token if it's still valid (with a 5-minute safety buffer)
        if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _tokenExpiry)
        {
            return _accessToken;
        }

        Console.WriteLine("\n[Auth] Access token expired or missing. Generating a fresh one...");

        var requestBody = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("refresh_token", _refreshToken),
            new KeyValuePair<string, string>("client_id", _clientId),
            new KeyValuePair<string, string>("client_secret", _clientSecret),
            new KeyValuePair<string, string>("grant_type", "refresh_token")
        });

        // Notice we are using .in here to match your specific data center
        var response = await _httpClient.PostAsync("https://accounts.zoho.in/oauth/v2/token", requestBody);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        _accessToken = doc.RootElement.GetProperty("access_token").GetString();
        int expiresIn = doc.RootElement.GetProperty("expires_in").GetInt32();

        _tokenExpiry = DateTime.UtcNow.AddSeconds(expiresIn - 300); // 5-minute buffer

        Console.WriteLine("[Auth] Successfully generated new access token!");

        return _accessToken;
    }
}