using Azure.Data.Tables;
using System.Collections.Generic;
using System.Threading.Tasks;
using TableStoragePractice.Models;

namespace TableStoragePractice.Services
{
    public class OrderTableStorageService
    {
        private readonly TableClient _tableClient;

        public OrderTableStorageService(IConfiguration configuration)
        {
            var connectionString = configuration["AzureStorage:ConnectionString"];
            var tableName = "Orders"; // separate table from Customers & Products

            _tableClient = new TableClient(connectionString, tableName);
            _tableClient.CreateIfNotExists();
        }

        // Add an order
        public async Task AddOrderAsync(Order order)
        {
            await _tableClient.AddEntityAsync(order);
        }

        // List all orders
        public async Task<List<Order>> GetOrdersAsync()
        {
            var orders = new List<Order>();
            var queryResults = _tableClient.QueryAsync<Order>();

            await foreach (Order o in queryResults)
            {
                orders.Add(o);
            }

            return orders;
        }
    }
}