namespace WebAppCoreProduc1.Services
{
    public interface IPersonalDiscountService
    {
        decimal? CalcPriceDiscount(decimal? price, double discont);
    }
}
