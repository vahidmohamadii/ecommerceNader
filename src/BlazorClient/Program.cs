using BlazorClient;
using BlazorClient.Services;
using BlazorClient.State;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri("http://localhost:5020/") });
builder.Services.AddScoped<ApiClient>();
builder.Services.AddSingleton<CartState>();
await builder.Build().RunAsync();
