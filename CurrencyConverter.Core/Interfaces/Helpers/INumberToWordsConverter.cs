namespace CurrencyConverter.Core.Interfaces.Helpers
{
    // [ISP] Interface Segregation Principle: Dedicated strictly to digit-to-word conversion.
    public interface INumberToWordsConverter
    {
        string ConvertToWords(long number);
    }
}