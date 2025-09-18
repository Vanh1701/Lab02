using Lab02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lab02.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult GetProducts()
        {
            List<Product> products = new List<Product>()
            {
                new Product(){ ProductId = 1, ProductName="Trek 820 - 2016", YearRelease=2016, Price=379.99},
                new Product(){ ProductId = 2, ProductName="Ritchay Timberwolf Frameset - 2016", YearRelease=2016, Price=749.99},
                new Product(){ ProductId = 3, ProductName="Surly Wednesday Frameset - 2016", YearRelease=2016, Price=999.99},
                new Product(){ ProductId = 4, ProductName="Trek Fuel EX 8 29 - 2016", YearRelease=2016, Price=2899.99},
                new Product(){ ProductId = 5, ProductName="Heller Shagamaw Frame - 2016", YearRelease=2016, Price=1320.99},
                new Product(){ ProductId = 6, ProductName="Surly Ice Cream Truck Frameset - 2016", YearRelease=2016, Price=469.99},
                new Product(){ ProductId = 7, ProductName="Trek Slash 8 27.5 - 2016", YearRelease=2016, Price=3999.99},
                new Product(){ ProductId = 8, ProductName="Trek Remedy 29 Carbon Frameset - 2016", YearRelease=2016, Price=1799.99},
                new Product(){ ProductId = 9, ProductName="Trek Conduit+ - 2016", YearRelease=2016, Price=2999.99},
                new Product(){ ProductId = 10, ProductName="Surly Straggler - 2016", YearRelease=2016, Price=1549.0},
                new Product(){ ProductId = 11, ProductName="Surly Straggler 650b - 2016", YearRelease=2016, Price=1680.99},
                new Product(){ ProductId = 12, ProductName="Electra Townie Original 21D - 2016", YearRelease=2016, Price=549.99},
                new Product(){ ProductId = 13, ProductName="Electra Cruiser 1 (24-Inch) - 2016", YearRelease=2016, Price=269.99},
                new Product(){ ProductId = 14, ProductName="Electra Girl's Hawaii 1 (16-inch) - 2015/2016", YearRelease=2016, Price=269.99},
            };

            ViewBag.products = products;
            // Trả về View có tên là Products.cshtml trong thư mục /Views/Product
            return View("Products");
        }
    }
}