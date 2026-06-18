using System.ServiceModel;

namespace CurrencyExchange.Service
{
    [ServiceContract]
    public interface ICurrencyService
    {
        [OperationContract]
        decimal CalculateExchange(string currency, decimal amount, string transactionType);
    }
} 