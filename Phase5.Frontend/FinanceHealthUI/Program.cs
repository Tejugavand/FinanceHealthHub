using FinanceHealthUI.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<FinanceHealthUI.App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Use a named HttpClient so both ApiService and AppAuthStateProvider
// share the EXACT SAME HttpClient instance (same scope = same object in WASM).
// This ensures that when AppAuthStateProvider sets the Authorization header,
// ApiService's subsequent calls actually carry that Bearer token.
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5142/") });

builder.Services.AddScoped<ApiService>();

// Register AppAuthStateProvider first, then alias it as AuthenticationStateProvider.
// Both resolve to the same scoped instance so header mutations are shared.
builder.Services.AddScoped<AppAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<AppAuthStateProvider>());

builder.Services.AddAuthorizationCore();
builder.Services.AddMudServices();

await builder.Build().RunAsync();