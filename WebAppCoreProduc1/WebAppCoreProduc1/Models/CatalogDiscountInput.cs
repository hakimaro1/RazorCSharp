using System.ComponentModel.DataAnnotations;

namespace WebAppCoreProduc1.Models
{
    public class CatalogDiscountInput
    {
        [Display(Name = "Каталогная скидка (%)")]
        [Range(0, 100, ErrorMessage = "Процент каталогной скидки от 0 до 100")]
        public double Percent { get; set; } = 15;
    }
}
