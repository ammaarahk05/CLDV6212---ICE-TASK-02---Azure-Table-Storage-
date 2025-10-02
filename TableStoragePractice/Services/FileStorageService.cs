using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace TableStoragePractice.Services
{
    // Service to upload/download files to an Azure File Share
    public class FileStorageService
    {
        private readonly ShareClient _shareClient;

        // Constructor: create the ShareClient for a given share name
        public FileStorageService(IConfiguration configuration)
        {
            string connectionString = configuration["AzureStorage:ConnectionString"]!;
            string shareName = configuration["AzureStorage:FileShareName"] ?? "practice-contracts";

            _shareClient = new ShareClient(connectionString, shareName);
            _shareClient.CreateIfNotExists(); // ensure the share exists
        }

        // Uploads a file; returns the stored filename (GUID_originalname.ext)
        public async Task<string?> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            // create a safe unique filename: GUID_originalfilename.ext
            string originalName = Path.GetFileName(file.FileName);
            string storedFileName = $"{Guid.NewGuid()}_{originalName}";

            // Use the root directory (you can create subfolders if you want)
            var rootDir = _shareClient.GetRootDirectoryClient();
            var fileClient = rootDir.GetFileClient(storedFileName);

            // Create the file on the share with the correct length
            await fileClient.CreateAsync(file.Length);

            // Upload the file content as a single range (simple and works for small/medium files)
            using var stream = file.OpenReadStream();
            await fileClient.UploadRangeAsync(
                new HttpRange(0, file.Length),
                stream
            );

            return storedFileName;
        }

        // Lists file names in the root of the share
        public async Task<List<string>> ListFilesAsync()
        {
            var rootDir = _shareClient.GetRootDirectoryClient();
            var files = new List<string>();

            await foreach (ShareFileItem item in rootDir.GetFilesAndDirectoriesAsync())
            {
                if (!item.IsDirectory)
                    files.Add(item.Name);
            }

            return files;
        }

        // Downloads a file and returns a stream (caller should dispose)
        public async Task<Stream?> DownloadFileAsync(string storedFileName)
        {
            if (string.IsNullOrWhiteSpace(storedFileName))
                return null;

            var rootDir = _shareClient.GetRootDirectoryClient();
            var fileClient = rootDir.GetFileClient(storedFileName);

            // If the file does not exist you'll get an exception — caller can handle it
            ShareFileDownloadInfo download = await fileClient.DownloadAsync();
            return download.Content;
        }
    }
}