using System.Net.Http.Json;
using TransactionService.DTOs;

namespace TransactionService.Services
{
    public class ProductClient
    {
        private readonly HttpClient _http;

        public ProductClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<ProductExternalDto?> GetProduct(int productId)
        {
            return await _http.GetFromJsonAsync<ProductExternalDto>(
                $"api/products/{productId}");
        }

        public async Task<bool> UpdateStock(int productId, int newStock)
        {
            var product = await GetProduct(productId);
            if (product == null) return false;

            product.Stock = newStock;

            var response = await _http.PutAsJsonAsync(
                $"api/products/{productId}", product);

            return response.IsSuccessStatusCode;
        }
    }
}
