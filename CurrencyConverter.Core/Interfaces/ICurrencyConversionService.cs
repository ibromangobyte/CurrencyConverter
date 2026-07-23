namespace CurrencyConverter.Core.Interfaces
{
    // [DIP] Dependency Inversion Principle: High-level orchestration contract.
    public interface ICurrencyConversionService
    {
        string ConvertToCurrencyWords(string rawInput);
    }
}