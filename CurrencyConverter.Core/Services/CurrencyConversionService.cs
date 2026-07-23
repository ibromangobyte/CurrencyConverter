using CurrencyConverter.Core;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Core.Interfaces.Helpers;
using System;

namespace CurrencyConverter.Core.Services
{
    public class CurrencyConversionService : ICurrencyConversionService
    {
        private readonly IInputValidator _validator;
        private readonly INumberToWordsConverter _numberConverter;
        private readonly ICurrencyFormatterFactory _formatterFactory;

        public CurrencyConversionService(
            IInputValidator validator,
            INumberToWordsConverter numberConverter,
            ICurrencyFormatterFactory formatterFactory)
        {
            _validator = validator;
            _numberConverter = numberConverter;
            _formatterFactory = formatterFactory;
        }

        public string ConvertToCurrencyWords(string input)
        {
            if (!_validator.TryValidate(input, out decimal output, out string errorMessage))
            {
                throw new ArgumentException(errorMessage);
            }

            long units = (long)Math.Floor(output);
            long fractionalUnits = (long)Math.Round((output - units) * Constants.NumericLimits.FractionalScaleFactor);

            string words = _numberConverter.ConvertToWords(units);
            string fractionalWords = _numberConverter.ConvertToWords(fractionalUnits);

            ICurrencyFormatter formatter = _formatterFactory.GetFormatter(Constants.CurrencyCodes.Usd);
            return formatter.Format(units, fractionalUnits, words, fractionalWords);
        }
    }
}