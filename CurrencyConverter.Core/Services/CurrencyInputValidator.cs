using System.Text.RegularExpressions;
using CurrencyConverter.Core;
using CurrencyConverter.Core.Interfaces;

namespace CurrencyConverter.Core.Services
{
    public class CurrencyInputValidator : IInputValidator
    {
        // Reference centralized regex pattern string constant
        private static readonly Regex CurrencyRegex = new Regex(
            Constants.RegexPatterns.CurrencyFormatPattern,
            RegexOptions.Compiled
        );

        public bool TryValidate(string input, out decimal output, out string errorMessage)
        {
            output = 0m;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = Constants.ValidationMessages.EmptyInput;
                return false;
            }

            string trimmed = input.Trim();

            if (!CurrencyRegex.IsMatch(trimmed))
            {
                errorMessage = Constants.ValidationMessages.InvalidFormat;
                return false;
            }

            if (!decimal.TryParse(trimmed, out output)
                || output < Constants.NumericLimits.MinimumSupportedAmount
                || output > Constants.NumericLimits.MaximumSupportedAmount)
            {
                errorMessage = Constants.ValidationMessages.OutOfRange;
                return false;
            }

            return true;
        }
    }
}