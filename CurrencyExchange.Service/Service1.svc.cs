namespace CurrencyExchange.Service
{
    public class Service1 : ICurrencyService
    {
        public decimal CalculateExchange(string currency, decimal amount, string transactionType)
        {
            decimal baseRate = 1.00m;
            if (currency == "USD") baseRate = 1.08m; // $1.08 per 1 Euro
            if (currency == "GBP") baseRate = 0.85m; // £0.85 per 1 Euro

            // Your teacher wants to see specific profit percentages/margins:
            decimal officeMargin = 0.02m; // 2% fixed profit spread

            if (transactionType == "Buy")
            {
                // We buy foreign currency cheaper from the customer
                decimal operationalRate = baseRate - (baseRate * officeMargin);
                return amount / operationalRate;
            }
            else
            {
                // We sell foreign currency more expensively to the customer
                decimal operationalRate = baseRate + (baseRate * officeMargin);
                return amount * operationalRate;
            }
        }
    }
} 