using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using FinanceHealthUI.Models;
using Microsoft.AspNetCore.Components.Authorization;

namespace FinanceHealthUI.Services;

/// <summary>
/// Manages authentication state for the Blazor WASM app.
///
/// KEY FIX: In Blazor WASM, all Scoped services share the same scope for the
/// lifetime of the page. This means the HttpClient injected here IS the same
/// object that ApiService receives — so setting Authorization headers here
/// will correctly affect all subsequent ApiService calls.
/// </summary>
public class AppAuthStateProvider : AuthenticationStateProvider
{
    private readonly HttpClient _http;
    private AuthResponse? _auth;

    public AppAuthStateProvider(HttpClient http) => _http = http;

    public AuthResponse? CurrentAuth => _auth;

    /// <summary>
    /// Gets the UserId from the stored JWT token, or Guid.Empty if not logged in.
    /// Use this to pass the correct userId to API calls that require it.
    /// </summary>
    public Guid GetUserId()
    {
        if (_auth == null || string.IsNullOrEmpty(_auth.Token))
            return Guid.Empty;

        var claims = ParseClaimsFromJwt(_auth.Token);
        var sub = claims.FirstOrDefault(c =>
            c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier" ||
            c.Type == "nameid" ||
            c.Type == "sub")?.Value;

        return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (_auth == null || string.IsNullOrEmpty(_auth.Token))
            return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));

        var claims = ParseClaimsFromJwt(_auth.Token);
        var identity = new ClaimsIdentity(claims, "jwt");
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _auth.Token);
        return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
    }

    public void SetAuth(AuthResponse auth)
    {
        _auth = auth;
        // Set the header on the shared HttpClient — ApiService uses the same instance
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public void ClearAuth()
    {
        _auth = null;
        _http.DefaultRequestHeaders.Authorization = null;
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    private static IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
    {
        var payload = jwt.Split('.')[1];
        var jsonBytes = Convert.FromBase64String(PadBase64(payload));
        var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(jsonBytes);
        return keyValuePairs?.Select(kvp => new Claim(kvp.Key, kvp.Value.ToString())) ?? [];
    }

    private static string PadBase64(string base64)
    {
        base64 = base64.Replace('-', '+').Replace('_', '/');
        return (base64.Length % 4) switch { 2 => base64 + "==", 3 => base64 + "=", _ => base64 };
    }
}