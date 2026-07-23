namespace CurrencyConverter.Core.Interfaces
{
    // [OCP] Open/Closed Principle: Strategy interface open for adding new currencies without editing existing code.
    public interface ICurrencyFormatter
    {
        string CurrencyCode { get; }
        string Format(long units, long fractionalUnits, string words, string fractionalWords);
    }
}