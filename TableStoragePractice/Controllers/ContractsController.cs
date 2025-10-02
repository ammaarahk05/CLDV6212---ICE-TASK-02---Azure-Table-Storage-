using Microsoft.AspNetCore.Mvc;
using TableStoragePractice.Services;

namespace TableStoragePractice.Controllers
{
    public class ContractsController : Controller
    {
        private readonly FileStorageService _fileService;

        public ContractsController(FileStorageService fileService)
        {
            _fileService = fileService;
        }

        // GET: /Contracts/Upload
        public IActionResult Upload()
        {
            return View();
        }

        // POST: /Contracts/Upload
        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile? contractFile)
        {
            if (contractFile == null || contractFile.Length == 0)
            {
                ModelState.AddModelError("", "Please choose a file to upload.");
                return View();
            }

            try
            {
                var storedName = await _fileService.UploadFileAsync(contractFile);
                TempData["Message"] = $"File uploaded: {storedName}";
                return RedirectToAction("List");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Upload failed: {ex.Message}");
                return View();
            }
        }

        // GET: /Contracts/List
        public async Task<IActionResult> List()
        {
            var files = await _fileService.ListFilesAsync();
            return View(files);
        }

        // GET: /Contracts/Download?fileName={storedFileName}
        public async Task<IActionResult> Download(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return NotFound();

            var stream = await _fileService.DownloadFileAsync(fileName);
            if (stream == null)
                return NotFound();

            // Derive user-friendly filename from stored name (split after underscore)
            var friendlyName = fileName.Contains("") ? fileName.Substring(fileName.IndexOf("''") + 1) : fileName;

            // Reset stream position just in case and return File result
            stream.Position = 0;
            return File(stream, "application/octet-stream", friendlyName);
        }
    }
}