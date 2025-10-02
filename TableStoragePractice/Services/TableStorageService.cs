using Azure.Data.Tables;
using System.Threading.Tasks;
using System.Collections.Generic;
using TableStoragePractice.Models; 

namespace TableStoragePractice.Services
{
    public class TableStorageService
    {
        private readonly TableClient _tableClient;

        // Constructor: sets up connection to Table Storage
        public TableStorageService(IConfiguration configuration)
        {
            var connectionString = configuration["AzureStorage:ConnectionString"];
            var tableName = configuration["AzureStorage:TableName"];

            _tableClient = new TableClient(connectionString, tableName);
            _tableClient.CreateIfNotExists(); // ensures table exists
        }

        // Add customer
        public async Task AddCustomerAsync(Customer customer)
        {
            await _tableClient.AddEntityAsync(customer);
        }

        // List all customers
        public async Task<List<Customer>> GetCustomersAsync()
        {
            var customers = new List<Customer>();

            var queryResults = _tableClient.QueryAsync<Customer>();

            await foreach (Customer c in queryResults)
            {
                customers.Add(c);
            }

            return customers;
        }
    }
}
