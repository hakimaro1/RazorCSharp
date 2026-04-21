namespace WebAppCoreProduc1.Services
{
    public class PersonalDiscountService : IPersonalDiscountService
    {
        public decimal? CalcPriceDiscount(decimal? price, double discont) =>
            price * (decimal?)discont / 100;
    }
}
