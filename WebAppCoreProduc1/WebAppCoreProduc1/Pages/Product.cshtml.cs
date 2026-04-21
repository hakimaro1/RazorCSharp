using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppCoreProduc1.Models;
using WebAppCoreProduc1.Services;

namespace WebAppCoreProduc1.Pages
{
    public class ProductModel : PageModel
    {
        private readonly IStandardDiscountService _standardDiscount;
        private readonly IPersonalDiscountService _personalDiscount;
        private readonly ICatalogDiscountService _catalogDiscount;

        public ProductModel(
            IStandardDiscountService standardDiscount,
            IPersonalDiscountService personalDiscount,
            ICatalogDiscountService catalogDiscount)
        {
            _standardDiscount = standardDiscount;
            _personalDiscount = personalDiscount;
            _catalogDiscount = catalogDiscount;
        }

        [BindProperty]
        public Product Product { get; set; } = new Product();

        [BindProperty]
        public CatalogDiscountInput CatalogDiscount { get; set; } = new CatalogDiscountInput();

        [BindProperty(Name = "discont")]
        [Display(Name = "Введите свою скидку(%)")]
        [Range(0.01, 100, ErrorMessage = "Укажите скидку от 0,01 до 100%")]
        public double Discont { get; set; }

        public string? MessageRezult { get; private set; }

        public void OnGet()
        {
            MessageRezult = "Для товара можно определить скидку";
        }

        public void OnPost()
        {
            RestrictModelState(nameof(Product));
            TryValidateModel(Product, nameof(Product));
            if (!ModelState.IsValid)
            {
                MessageRezult = "Переданы некорректные данные. Повторите ввод";
                return;
            }

            var result = _standardDiscount.CalcPrice(Product.Price);
            MessageRezult =
                $"Для товара {Product.Name} с ценой {Product.Price} скидка получится {result}";
        }

        public void OnPostDiscont()
        {
            RestrictModelState(nameof(Product), "discont");
            TryValidateModel(Product, nameof(Product));
            ValidateDiscontAttributes();
            if (!ModelState.IsValid)
            {
                MessageRezult = "Переданы некорректные данные. Повторите ввод";
                return;
            }

            var result = _personalDiscount.CalcPriceDiscount(Product.Price, Discont);
            MessageRezult =
                $"Для товара {Product.Name} с ценой {Product.Price} и скидкой {Discont} получится {result}";
        }

        public void OnPostCatalog()
        {
            RestrictModelState(nameof(Product), nameof(CatalogDiscount));
            TryValidateModel(Product, nameof(Product));
            TryValidateModel(CatalogDiscount, nameof(CatalogDiscount));
            if (!ModelState.IsValid)
            {
                MessageRezult = "Переданы некорректные данные. Повторите ввод";
                return;
            }

            var result = _catalogDiscount.CalcPriceCatalog(Product.Price, CatalogDiscount.Percent);
            MessageRezult =
                $"Каталог: для товара {Product.Name} при цене {Product.Price} скидка {CatalogDiscount.Percent}% составит {result}";
        }

        private void RestrictModelState(params string[] prefixes)
        {
            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var prefix in prefixes)
            {
                allowed.Add(prefix);
                foreach (var key in ModelState.Keys)
                {
                    if (key.StartsWith(prefix + ".", StringComparison.Ordinal))
                        allowed.Add(key);
                }
            }

            foreach (var key in ModelState.Keys.ToList())
            {
                if (!allowed.Contains(key))
                    ModelState.Remove(key);
            }
        }

        private void ValidateDiscontAttributes()
        {
            var results = new List<ValidationResult>();
            var ctx = new ValidationContext(this, null, null);
            ctx.MemberName = nameof(Discont);
            if (Validator.TryValidateProperty(Discont, ctx, results))
                return;

            foreach (var r in results)
                ModelState.AddModelError("discont", r.ErrorMessage ?? "Некорректная скидка");
        }
    }
}

