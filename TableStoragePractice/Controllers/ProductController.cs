using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using TableStoragePractice.Models;
using TableStoragePractice.Services;

namespace TableStoragePractice.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductTableStorageService _productTableService;
        private readonly ProductBlobStorageService _blobService;

        public ProductController(ProductTableStorageService productTableService, ProductBlobStorageService blobService)
        {
            _productTableService = productTableService;
            _blobService = blobService;
        }

        // GET: Product/Add
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // POST: Product/Add
        [HttpPost]
        public async Task<IActionResult> Add(Product product, IFormFile? imageFile)
        {
            // Log start of POST
            Console.WriteLine("POST Add Product called");

            // Check ModelState
            if (!ModelState.IsValid)
            {
                Console.WriteLine("ModelState is INVALID. Errors:");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
                return View(product);
            }

            Console.WriteLine("ModelState is VALID");

            // Upload image if provided
            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    product.ImageFileName = await _blobService.UploadFileAsync(imageFile);
                    Console.WriteLine($"Image uploaded successfully: {product.ImageFileName}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Image upload FAILED: {ex.Message}");
                    // Optional: add model error so user sees it
                    ModelState.AddModelError("", "Image upload failed. Try again.");
                    return View(product);
                }
            }

            // Ensure PartitionKey and RowKey are set
            product.PartitionKey = "Product";
            product.RowKey = Guid.NewGuid().ToString();

            // Save product to Table Storage
            try
            {
                await _productTableService.AddProductAsync(product);
                Console.WriteLine("Product successfully added to Table Storage");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save product: {ex.Message}");
                // Optional: add model error so user sees it
                ModelState.AddModelError("", "Failed to save product. Check table storage connection.");
                return View(product);
            }

            // Redirect to list after success
            return RedirectToAction("List");
        }

        // GET: Product/List
        public async Task<IActionResult> List()
        {
            var products = await _productTableService.GetAllProductsAsync();

            // Convert ImageFileName to full blob URL
            foreach (var product in products)
            {
                if (!string.IsNullOrEmpty(product.ImageFileName))
                {
                    product.ImageFileName = _blobService.GetBlobUrl(product.ImageFileName);
                }
            }

            return View(products);
        }
    }
}