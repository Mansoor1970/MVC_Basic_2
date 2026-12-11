using Microsoft.AspNetCore.Mvc;
using MVC_Basic_2.Models;
using MVC_Basic_2.Services;

namespace MVC_Basic_2.Controllers
{
    public class AssignmentController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICustomerService _customerService;

        public AssignmentController(
            IProductService productService,
            ICustomerService customerService)
        {
            _productService = productService;
            _customerService = customerService;
        }

        [HttpGet]
        public IActionResult CreateProduct()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                _productService.Create(product);

                return RedirectToAction("Index");
            }

            return View(product);
        }

        [HttpGet]
        public IActionResult CreateCustomer()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateCustomer(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _customerService.Create(customer);

                return RedirectToAction("Index");
            }

            return View(customer);
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}