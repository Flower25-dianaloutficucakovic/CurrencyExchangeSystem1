using System;

namespace CurrencyExchange.Data
{
    public class ExchangeRate
    {
        public int Id { get; set; }
        public string CurrencyCode { get; set; } // "USD", "EUR", "GBP"
        public decimal MidMarketRate { get; set; } // The real global market rate
        public decimal BuyRate { get; set; }  // Market rate minus 2% fee (What we pay a client)
        public decimal SellRate { get; set; } // Market rate plus 2% fee (What we charge a client)
    }
} 