namespace WebAppCoreProduc1.Services
{
    public class StandardDiscountService : IStandardDiscountService
    {
        public decimal? CalcPrice(decimal? price) => price * (decimal?)0.18;
    }
}
