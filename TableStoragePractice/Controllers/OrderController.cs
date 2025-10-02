using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TableStoragePractice.Models;
using TableStoragePractice.Services;

namespace TableStoragePractice.Controllers
{
    public class OrderController : Controller
    {
        private readonly OrderTableStorageService _orderService;
        private readonly OrderQueueStorageService _queueService;

        // Constructor ensures both services are always initialized
        public OrderController(OrderTableStorageService orderService, OrderQueueStorageService queueService)
        {
            _orderService = orderService;
            _queueService = queueService;
        }

        // GET: /Order/ProcessNext
        public async Task<IActionResult> ProcessNext()
        {
            string? message = await _queueService.ReceiveMessageAsync();
            if (message == null)
            {
                TempData["Message"] = "No orders in the queue.";
            }
            else
            {
                TempData["Message"] = $"Processed order: {message}";
            }

            return RedirectToAction("List");
        }

        // GET: /Order/List
        public async Task<IActionResult> List()
        {
            var orders = await _orderService.GetOrdersAsync();
            return View(orders);
        }

        // GET: /Order/Add
        public IActionResult Add()
        {
            return View();
        }

        // POST: /Order/Add
        [HttpPost]
        public async Task<IActionResult> Add(Order order)
        {
            if (ModelState.IsValid)
            {
                // Save order to table storage
                await _orderService.AddOrderAsync(order);

                // Send a message to the queue about the new order
                await _queueService.SendMessageAsync($"New order created: {order.RowKey}");

                // Redirect to list page
                return RedirectToAction("List");
            }

            return View(order);
        }
    }
}