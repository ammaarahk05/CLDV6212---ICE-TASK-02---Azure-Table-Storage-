using Azure.Data.Tables;
using System.Collections.Generic;
using System.Threading.Tasks;
using TableStoragePractice.Models;

namespace TableStoragePractice.Services
{
    public class ProductTableStorageService
    {
        private readonly TableClient _tableClient;

        public ProductTableStorageService(IConfiguration configuration)
        {
            var connectionString = configuration["AzureStorage:ConnectionString"];
            var tableName = "Products"; // separate table from Customers

            _tableClient = new TableClient(connectionString, tableName);
            _tableClient.CreateIfNotExists(); // ensures table exists
        }

        // Add a product
        public async Task AddProductAsync(Product product)
        {
            await _tableClient.AddEntityAsync(product);
        }

        // Lists all products
        public async Task<List<Product>> GetAllProductsAsync()
        {
            var products = new List<Product>();
            var queryResults = _tableClient.QueryAsync<Product>();

            await foreach (Product p in queryResults)
            {
                products.Add(p);
            }

            return products;
        }
    }
}