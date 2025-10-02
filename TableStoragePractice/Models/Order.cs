using System;
using System.ComponentModel.DataAnnotations;
using Azure;
using Azure.Data.Tables;

namespace TableStoragePractice.Models
{
    public class Order : ITableEntity
    {
        // PartitionKey groups orders logically
        public string PartitionKey { get; set; } = "Order";

        // RowKey is unique per order
        public string RowKey { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string? CustomerName { get; set; }  // To link to Customer

        [Required]
        public string? ProductName { get; set; }   // To link to Product

        [Required]
        public int Quantity { get; set; }

        public double TotalPrice { get; set; }

        // ITableEntity requirements
        public ETag ETag { get; set; }
        public DateTimeOffset? Timestamp { get; set; }

        public Order() { }

        public Order(string customerName, string productName, int quantity, double totalPrice)
        {
            CustomerName = customerName;
            ProductName = productName;
            Quantity = quantity;
            TotalPrice = totalPrice;
        }
    }
}