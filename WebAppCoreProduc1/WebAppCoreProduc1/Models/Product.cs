using System.ComponentModel.DataAnnotations;

namespace WebAppCoreProduc1.Models
{
    public class Product
    {
        [Required(ErrorMessage = "Поле не должно быть пустым")]
        [StringLength(10, ErrorMessage = "Название не должно превышать {1} символов")]
        [Display(Name = "Название товара")]
        public string Name { get; set; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Вне разрешенного диапазона")]
        [Display(Name = "Цена товара")]
        public decimal? Price { get; set; }
    }
}
