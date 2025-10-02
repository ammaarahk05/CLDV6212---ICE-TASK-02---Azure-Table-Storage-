using System;
using System.ComponentModel.DataAnnotations;
using Azure;
using Azure.Data.Tables;

namespace TableStoragePractice.Models
{
    public class Customer : ITableEntity
    {
        public string PartitionKey { get; set; } = "Customer";

        public string RowKey { get; set; } = Guid.NewGuid().ToString();

        [Required, MaxLength(100)]
        public string? Name { get; set; }

        [Required, EmailAddress, MaxLength(200)]
        public string? Email { get; set; }

        public ETag ETag { get; set; }

        public DateTimeOffset? Timestamp { get; set; }

        public Customer() { }

        public Customer(string name, string email)
        {
            Name = name;
            Email = email;
        }
    }
}