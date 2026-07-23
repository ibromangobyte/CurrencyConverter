using CurrencyConverter.Core;
using CurrencyConverter.Core.Interfaces;

namespace CurrencyConverter.Core.Formatters
{
    public class UsdCurrencyFormatter : ICurrencyFormatter
    {
        public string CurrencyCode => Constants.CurrencyCodes.Usd;

        public string Format(long units, long fractionalUnits, string words, string fractionalWords)
        {
            string dollarLabel = units == 1
                ? Constants.UsdLabels.DollarSingular
                : Constants.UsdLabels.DollarPlural;

            string centLabel = fractionalUnits == 1
                ? Constants.UsdLabels.CentSingular
                : Constants.UsdLabels.CentPlural;

            return $"{words} {dollarLabel} {Constants.UsdLabels.AndSeparator} {fractionalWords} {centLabel}";
        }
    }
}