using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations;
using MVC_Basic_2.Models;
using MVC_Basic_2.Services;

namespace MVC_Basic_2.Controllers
{
    public class AssignmentController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICustomerService _customerService;

        public AssignmentController(IProductService productService,ICustomerService customerService)
        {
            _productService = productService;
            _customerService = customerService;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult CreateProduct()
        {
            return View(); //Implicit View discovery.
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                _productService.Create(product);
                // Preserve the success message across the redirect.
                TempData["SuccessMessage"] = $"Product '{product.Name}'created successfully.";
                // Display the updated product list after successful creation.
                // Redirect to the details page of the saved product.
                return RedirectToAction("DetailsProduct", new { id = product.Id });
            }

            // Redisplay the form if validation fails.
            return View(product);
        }

        [HttpGet]
        public IActionResult ShowProducts()
        {
            // Retrieve all products in alphabetical order.
            var products = _productService.GetAll();

            // Pass the product list to the explicitly selected view.
            return View("~/Views/Product/Index.cshtml", products);
        }

        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            // Retrieve the selected product from the database.
            var product = _productService.GetById(id);
            // Prevent editing a product that does not exist.
            if (product == null)
            {
                return NotFound();
            }
            // Display the form with the existing product values.
            return View("~/Views/Product/Edit.cshtml", product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProduct(Product product)
        {
            // Validate the submitted product information.
            if (ModelState.IsValid)
            {
                // Update the existing database record.
                _productService.Update(product);
                // Preserve the success message across the redirect.
                TempData["SuccessMessage"] = $"Product '{product.Name}' updated successfully.";
                // Display only the updated product using its Id.
                return RedirectToAction("DetailsProduct",new { id = product.Id });
            }
            // Redisplay the form with validation errors.
            return View("~/Views/Product/Edit.cshtml", product);
        }

        [HttpGet]
        public IActionResult DetailsProduct(int id)
        {
            // Retrieve a specific product using its primary key.
            var product = _productService.GetById(id);

            // Return HTTP 404 if the product does not exist.
            if (product == null)
            {
                return NotFound();
            }

            // Explicit view discovery and pass the selected product.
            return View("~/Views/Product/Details.cshtml", product);
        }

        // Display the product before confirming deletion.
        [HttpGet]
        public IActionResult DeleteProduct(int id)
        {
            var product = _productService.GetById(id);

            if (product == null)
            {
                return NotFound();
            }

            return View("~/Views/Product/Delete.cshtml", product);
        }

        // Delete the product after user confirmation.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteProduct(Product product)
        {
            var existingProduct = _productService.GetById(product.Id);

            if (existingProduct == null)
            {
                return NotFound();
            }

            _productService.Delete(existingProduct);

            TempData["SuccessMessage"] = $"Product '{product.Name}' deleted successfully.";

            return RedirectToAction("ShowProducts");
        }


        [HttpGet]
        public IActionResult CreateCustomer()
        {
            return View("~/Views/Customer/Create.cshtml");// Explicit View discovery (by path).
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateCustomer(Customer customer)
        {
            if (ModelState.IsValid)
            {
                if (_customerService.EmailExists(customer.Email))
                {
                    ModelState.AddModelError("Email","This email address is already registered.");
                }
                else
                {
                    _customerService.Create(customer);

                    return RedirectToAction("DetailsCustomer", new {id = customer.Id});
                }
            }

            return View("~/Views/Customer/Create.cshtml", customer);
        }

        // Retrieve all customers and display the customer list.
        [HttpGet]
        public IActionResult ShowCustomers()
        {
            var customers = _customerService.GetAll()
                .OrderBy(c => c.Name)
                .ToList();
            return View("~/Views/Customer/Index.cshtml", customers);
        }

        // Retrieve a specific customer using their Id.
        [HttpGet]
        public IActionResult DetailsCustomer(int id)
        {
            var customer = _customerService.GetById(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View("~/Views/Customer/Details.cshtml", customer);
        }

        // Retrieve the customer and display the edit form.
        [HttpGet]
        public IActionResult EditCustomer(int id)
        {
            var customer = _customerService.GetById(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View("~/Views/Customer/Edit.cshtml", customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditCustomer(Customer customer)
        {
            if (ModelState.IsValid)
            {
                // Check whether another customer uses this email.
                bool emailExists = _customerService.GetAll()
                    .Any(c => c.Email == customer.Email
                           && c.Id != customer.Id);
                if (emailExists)
                {
                    ModelState.AddModelError("Email",
                        "This email address already exists.");
                }
                else
                {
                    _customerService.Update(customer);

                    TempData["SuccessMessage"] =
                        $"Customer '{customer.Name}' updated successfully.";

                    return RedirectToAction("DetailsCustomer",
                        new { id = customer.Id });
                }
            }

            return View("~/Views/Customer/Edit.cshtml", customer);
        }

        [HttpGet]
        public IActionResult DeleteCustomer(int id)
        {
            var customer = _customerService.GetById(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View("~/Views/Customer/Delete.cshtml", customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCustomerConfirmed(int id)
        {
            var customer = _customerService.GetById(id);

            if (customer == null)
            {
                return NotFound();
            }

            _customerService.Delete(customer);

            TempData["SuccessMessage"] =$"Customer {customer.Name} deleted successfully.";

            return RedirectToAction("ShowCustomers");
        }


    }
}