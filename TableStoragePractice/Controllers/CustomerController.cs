using Microsoft.AspNetCore.Mvc;
using TableStoragePractice.Models;
using TableStoragePractice.Services;
using System.Threading.Tasks;



namespace TableStoragePractice.Controllers
{
    public class CustomerController : Controller
    {
        private readonly TableStorageService _tableStorageService;

        public CustomerController(TableStorageService tableStorageService)
        {
            _tableStorageService = tableStorageService;
        }

        // GET: /Customer/List
        public async Task<IActionResult> List()
        {
            var customers = await _tableStorageService.GetCustomersAsync();
            return View(customers);
        }

        // GET: /Customer/Add
        public IActionResult Add()
        {
            return View();
        }

        // POST: /Customer/Add
        [HttpPost]
        public async Task<IActionResult> Add(Customer customer)
        {
            if (ModelState.IsValid)
            {
                customer.PartitionKey = "Customer";
                customer.RowKey = Guid.NewGuid().ToString(); // unique ID
                await _tableStorageService.AddCustomerAsync(customer);
                return RedirectToAction("List");
            }
            return View(customer);
        }
    }
}
