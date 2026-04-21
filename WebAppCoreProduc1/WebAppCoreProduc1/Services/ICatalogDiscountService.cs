namespace WebAppCoreProduc1.Services
{
    public interface ICatalogDiscountService
    {
        decimal? CalcPriceCatalog(decimal? price, double percent);
    }
}
