using Microsoft.AspNetCore.Mvc;
using Bai2.Models;

namespace Bai2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        // In-memory database simulation
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop Dell XPS 13", Description = "Laptop cao cấp, màn hình 13 inch", Price = 25000000, Stock = 10 },
            new Product { Id = 2, Name = "iPhone 15 Pro", Description = "Điện thoại Apple mới nhất", Price = 30000000, Stock = 15 },
            new Product { Id = 3, Name = "Samsung Galaxy S24", Description = "Điện thoại Samsung flagship", Price = 22000000, Stock = 20 }
        };

        private static int _nextId = 4;

        /// <summary>
        /// GET /api/products - Lấy danh sách tất cả sản phẩm 
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAllProducts()
        {
            return Ok(_products);
        }

        /// <summary>
        /// GET /api/products/{id} - Lấy thông tin sản phẩm theo ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Product> GetProductById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new { message = $"Không tìm thấy sản phẩm với ID {id}" });
            }

            return Ok(product);
        }

        /// <summary>
        /// POST /api/products - Thêm sản phẩm mới
        /// </summary>
        [HttpPost]
        public ActionResult<Product> CreateProduct([FromBody] Product product)
        {
            if (product == null)
            {
                return BadRequest(new { message = "Dữ liệu sản phẩm không hợp lệ" });
            }

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                return BadRequest(new { message = "Tên sản phẩm không được để trống" });
            }

            if (product.Price < 0)
            {
                return BadRequest(new { message = "Giá sản phẩm phải lớn hơn hoặc bằng 0" });
            }

            product.Id = _nextId++;
            product.CreatedAt = DateTime.Now;
            _products.Add(product);

            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }

        /// <summary>
        /// PUT /api/products/{id} - Cập nhật thông tin sản phẩm
        /// </summary>
        [HttpPut("{id}")]
        public ActionResult<Product> UpdateProduct(int id, [FromBody] Product updatedProduct)
        {
            if (updatedProduct == null)
            {
                return BadRequest(new { message = "Dữ liệu sản phẩm không hợp lệ" });
            }

            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new { message = $"Không tìm thấy sản phẩm với ID {id}" });
            }

            if (string.IsNullOrWhiteSpace(updatedProduct.Name))
            {
                return BadRequest(new { message = "Tên sản phẩm không được để trống" });
            }

            if (updatedProduct.Price < 0)
            {
                return BadRequest(new { message = "Giá sản phẩm phải lớn hơn hoặc bằng 0" });
            }

            // Update product properties
            product.Name = updatedProduct.Name;
            product.Description = updatedProduct.Description;
            product.Price = updatedProduct.Price;
            product.Stock = updatedProduct.Stock;

            return Ok(product);
        }

        /// <summary>
        /// DELETE /api/products/{id} - Xóa sản phẩm theo ID
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new { message = $"Không tìm thấy sản phẩm với ID {id}" });
            }

            _products.Remove(product);

            return Ok(new { message = $"Đã xóa sản phẩm ID {id} thành công", deletedProduct = product });
        }
    }
}
