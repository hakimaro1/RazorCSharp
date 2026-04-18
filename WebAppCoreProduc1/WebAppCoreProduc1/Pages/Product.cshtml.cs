using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppCoreProduc1.Models;

namespace WebAppCoreProduc1.Pages
{
    public class ProductModel : PageModel
    {
        public bool IsCorrect { get; set; } = true;
        public Product? Product { get; set; }

        public string? MessageRezult { get; private set; }

        public void OnGet()
        {
            MessageRezult = "Для товара можно определить скидку";
        }

        public void OnPost(string name, decimal? price)
        {
            Product = new Product();
            if (price == null || price < 0 || string.IsNullOrEmpty(name))
            {
                IsCorrect = false;
                MessageRezult = "Переданы некорректные данные. Повторите ввод";
                return;
            }

            var result = price * (decimal?)0.18;
            MessageRezult = $"Для товара {name} с ценой {price} скидка получится {result}";
            Product.Price = price;
            Product.Name = name;
        }

        public void OnPostDiscont(string name, decimal? price, double discont)
        {
            Product = new Product();
            if (price == null || price < 0 || string.IsNullOrEmpty(name))
            {
                IsCorrect = false;
                MessageRezult = "Переданы некорректные данные. Повторите ввод";
                return;
            }

            var result = price * (decimal?)(discont / 100.0);
            MessageRezult =
                $"Для товара {name} с ценой {price} и скидкой {discont} получится {result}";
            Product.Price = price;
            Product.Name = name;
        }

        public void OnPostCatalog(string name, decimal? price)
        {
            Product = new Product();
            if (price == null || price < 0 || string.IsNullOrEmpty(name))
            {
                IsCorrect = false;
                MessageRezult = "Переданы некорректные данные. Повторите ввод";
                return;
            }

            var result = price * 0.15m;
            MessageRezult =
                $"Каталог: для товара {name} при цене {price} скидка 15% составит {result}";
            Product.Price = price;
            Product.Name = name;
        }
    }
}
