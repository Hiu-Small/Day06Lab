using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day06Lab.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Tên sản phẩm")]
        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [MinLength(6, ErrorMessage = "Tên sản phẩm ít nhất 6 ký tự")]
        [MaxLength(150, ErrorMessage = "Tên sản phẩm tối đa 150 ký tự")]
        public string Name { get; set; }

        [Display(Name = "Ảnh sản phẩm")]
        [Required(ErrorMessage = "Ảnh sản phẩm không được để trống")]
        public string Image { get; set; }

        [Display(Name = "Giá bán")]
        [Required(ErrorMessage = "Giá bán không được để trống")]
        [Range(100000, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 100.000")]
        public float Price { get; set; }

        [Display(Name = "Giá khuyến mãi")]
        [Range(0, 1, ErrorMessage = "Khuyến mãi phải nằm trong khoảng từ 0 đến 1")]
        public float SalePrice { get; set; }

        [Display(Name = "Mô tả sản phẩm")]
        [MaxLength(1500, ErrorMessage = "Mô tả không vượt quá 1500 ký tự")]
        [RegularExpression(@"^(?!.*(admin|fake|fuck)).*$", ErrorMessage = "Mô tả không chứa các từ nhạy cảm")]
        public string Description { get; set; }

        [Display(Name = "Danh mục")]
        [Required(ErrorMessage = "Danh mục không được để trống")]
        public string Category { get; set; }

        //[ForeignKey("CategoryId")]
        //public Category Category { get; set; }
    }
}
