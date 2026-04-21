namespace WebAppCoreProduc1.Services
{
    public class CatalogDiscountService : ICatalogDiscountService
    {
        public decimal? CalcPriceCatalog(decimal? price, double percent) =>
            price * (decimal)(percent / 100.0);
    }
}
