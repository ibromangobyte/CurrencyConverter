namespace CurrencyConverter.Core.Interfaces
{
    // [ISP] Interface Segregation Principle: Dedicated strictly to validation contract.
    public interface IInputValidator
    {
        bool TryValidate(string input, out decimal output, out string errorMessage);
    }
}