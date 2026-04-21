using System.ComponentModel.DataAnnotations;

namespace Bai2.Models
{
    /// <summary>
    /// Model đại diện cho một sản phẩm trong hệ thống
    /// </summary>
    public class Product
    {
        /// <summary>
        /// ID duy nhất của sản phẩm (tự động tăng)
        /// </summary>
        /// <example>1</example>
        public int Id { get; set; }

        /// <summary>
        /// Tên sản phẩm
        /// </summary>
        /// <example>Laptop Dell XPS 13</example>
        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Tên sản phẩm phải từ 3-200 ký tự")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả chi tiết về sản phẩm
        /// </summary>
        /// <example>Laptop cao cấp với màn hình 13 inch, chip Intel Core i7, RAM 16GB</example>
        [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự")]
        public string? Description { get; set; }

        /// <summary>
        /// Giá bán sản phẩm (VNĐ)
        /// </summary>
        /// <example>25000000</example>
        [Required(ErrorMessage = "Giá sản phẩm là bắt buộc")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn hoặc bằng 0")]
        public decimal Price { get; set; }

        /// <summary>
        /// Số lượng sản phẩm trong kho
        /// </summary>
        /// <example>10</example>
        [Required(ErrorMessage = "Số lượng tồn kho là bắt buộc")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho phải lớn hơn hoặc bằng 0")]
        public int Stock { get; set; }

        /// <summary>
        /// Ngày tạo sản phẩm
        /// </summary>
        /// <example>2024-01-15T10:30:00</example>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
