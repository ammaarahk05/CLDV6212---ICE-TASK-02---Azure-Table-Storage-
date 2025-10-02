using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace TableStoragePractice.Services
{
    public class ProductBlobStorageService
    {
        private readonly BlobContainerClient _containerClient;

        public ProductBlobStorageService(IConfiguration configuration)
        {
            string connectionString = configuration["AzureStorage:ConnectionString"]!;
            string containerName = "practiceproductimages";

            _containerClient = new BlobContainerClient(connectionString, containerName);
            _containerClient.CreateIfNotExists();
        }

        // Uploads an image and returns the filename
        public async Task<string?> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            BlobClient blobClient = _containerClient.GetBlobClient(fileName);

            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream);
            }

            return fileName;
        }

        // Returns a URL to the blob (for display)
        public string? GetBlobUrl(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return null;

            BlobClient blobClient = _containerClient.GetBlobClient(fileName);
            return blobClient.Uri.ToString();
        }
    }
}