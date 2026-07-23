namespace CurrencyConverter.Core.Interfaces
{
    // DESIGN PATTERN: Factory Pattern Interface
    public interface ICurrencyFormatterFactory
    {
        ICurrencyFormatter GetFormatter(string currencyCode);
    }
}