using System.Net.Http.Json;
using BlazorClient.Models;
namespace BlazorClient.Services;
public class ApiClient(HttpClient http)
{
    public Task<PagedResult<ProductDto>?> GetProductsAsync(string? q = null) => http.GetFromJsonAsync<PagedResult<ProductDto>>($"api/products?search={q}");
    public Task<ProductDto?> GetProductAsync(Guid id) => http.GetFromJsonAsync<ProductDto>($"api/products/{id}");
    public Task<HttpResponseMessage> AddToCartAsync(Guid productId, int quantity) => http.PostAsJsonAsync("api/cart/items", new { productId, quantity });
}
