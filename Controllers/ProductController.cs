using Microsoft.AspNetCore.Mvc;
using Ldnk.Models;

namespace Ldnk.Controllers
{
    public class ProductController : Controller
    {
        private List<Category> GetCategories()
        {
            return new List<Category>
            {
                new Category { Id = 1, Name = "Quần áo" },
                new Category { Id = 2, Name = "Túi xách" },
                new Category { Id = 3, Name = "Đồng hồ" },
                new Category { Id = 4, Name = "Ti vi" },
                new Category { Id = 5, Name = "Tủ lạnh" },
                new Category { Id = 6, Name = "Máy bơm" },
                new Category { Id = 7, Name = "Quạt điện" },
                new Category { Id = 8, Name = "Lò sưởi" },
            };
        }

        private List<Product> GetProducts()
        {
            return new List<Product>
            {
                new Product {
                    Id = 1, Name = "Bộ đồ bơi cho trẻ em nam",
                    Image = "/images/products/01.png",
                    Price = 50000, SalePrice = 35000, CategoryId = 1,
                    Description = "Lorem ipsum dolor sit amet consectetur adipisicing elit. Ipsa eligendi, voluptatem perspiciatis qui delectus ab unde iure doloribus natus expedita, laborum blanditiis quaerat repellendus necessitatibus nam quo earum ex suscipit.",
                    Status = true, CreatedAt = new DateTime(2021, 7, 15)
                },
                new Product {
                    Id = 2, Name = "Bộ đồ bơi cho trẻ em nữ",
                    Image = "/images/products/02.png",
                    Price = 50000, SalePrice = 35000, CategoryId = 1,
                    Description = "Lorem ipsum dolor sit amet consectetur adipisicing elit.",
                    Status = true, CreatedAt = new DateTime(2021, 7, 15)
                },
                new Product {
                    Id = 3, Name = "Bộ đồ bơi cho trẻ em từ 3-5 tuổi",
                    Image = "/images/products/03.png",
                    Price = 50000, SalePrice = 35000, CategoryId = 1,
                    Description = "Lorem ipsum dolor sit amet consectetur adipisicing elit.",
                    Status = true, CreatedAt = new DateTime(2021, 7, 15)
                },
                new Product {
                    Id = 4, Name = "Bộ đồ bơi cho trẻ em thời trang",
                    Image = "/images/products/04.png",
                    Price = 50000, SalePrice = 35000, CategoryId = 1,
                    Description = "Lorem ipsum dolor sit amet consectetur adipisicing elit.",
                    Status = true, CreatedAt = new DateTime(2021, 7, 15)
                },
                new Product {
                    Id = 5, Name = "Túi thời trang mẫu mới 2021",
                    Image = "/images/products/05.png",
                    Price = 50000, SalePrice = 35000, CategoryId = 2,
                    Description = "Lorem ipsum dolor sit amet consectetur adipisicing elit.",
                    Status = true, CreatedAt = new DateTime(2021, 7, 15)
                },
                new Product {
                    Id = 6, Name = "Túi thời trang da cá sấu",
                    Image = "/images/products/06.png",
                    Price = 50000, SalePrice = 35000, CategoryId = 2,
                    Description = "Lorem ipsum dolor sit amet consectetur adipisicing elit.",
                    Status = true, CreatedAt = new DateTime(2021, 7, 15)
                },
            };
        }

        [Route("san-pham", Name = "product-index")]
        public IActionResult Index(int? categoryId)
        {
            var products = GetProducts();

            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value).ToList();
            }

            ViewBag.Categories = GetCategories();
            ViewBag.Products = products;

            return View();
        }

        [Route("san-pham/chi-tiet/{id}", Name = "product-detail")]
        public IActionResult Detail(int id)
        {
            var product = GetProducts().FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            ViewBag.Product = product;
            return View();
        }
    }
}
