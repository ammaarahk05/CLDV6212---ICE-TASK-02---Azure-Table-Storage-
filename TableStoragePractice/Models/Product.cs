using System;
using System.ComponentModel.DataAnnotations;
using Azure;
using Azure.Data.Tables;

namespace TableStoragePractice.Models
{
    public class Product : ITableEntity
    {
        // PartitionKey groups entities logically in Table Storage
        public string PartitionKey { get; set; } = "Product";

        // RowKey is unique per entity
        public string RowKey { get; set; } = Guid.NewGuid().ToString();

        [Required, MaxLength(100)]
        public string? Name { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        [Required]
        public double? Price { get; set; }

        // Stores the filename of the product image in Blob storage
        public string? ImageFileName { get; set; }

        // Required by ITableEntity
        public ETag ETag { get; set; }
        public DateTimeOffset? Timestamp { get; set; }

        // Parameterless constructor required
        public Product() { }

        // Optional convenience constructor
        public Product(string name, string description, double price, string imageFileName)
        {
            Name = name;
            Description = description;
            Price = price;
            ImageFileName = imageFileName;
        }
    }
}