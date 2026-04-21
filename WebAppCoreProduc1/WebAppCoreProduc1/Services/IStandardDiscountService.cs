namespace WebAppCoreProduc1.Services
{
    public interface IStandardDiscountService
    {
        decimal? CalcPrice(decimal? price);
    }
}
