using CurrencyConverter.Core.Formatters;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Core.Interfaces.Helpers;
using CurrencyConverter.Core.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace CurrencyConverter.Tests.UnitTests
{
    [TestClass]
    public class CurrencyConversionServiceTests
    {
        // Suppress CS8618 using null! since TestInitialize assigns it before each test runs
        private ICurrencyConversionService _conversionService = null!;

        [TestInitialize]
        public void TestInitialize()
        {
            IInputValidator validator = new CurrencyInputValidator();
            INumberToWordsConverter numberConverter = new NumberToWordsConverter();
            ICurrencyFormatter usdFormatter = new UsdCurrencyFormatter();

            var formatterFactory = new CurrencyFormatterFactory(new[] { usdFormatter });

            _conversionService = new CurrencyConversionService(validator, numberConverter, formatterFactory);
        }

        [TestMethod]
        [DataRow("0", "ZERO DOLLARS AND ZERO CENTS")]
        [DataRow("1.01", "ONE DOLLAR AND ONE CENT")]
        [DataRow("123.45", "ONE HUNDRED AND TWENTY-THREE DOLLARS AND FORTY-FIVE CENTS")]
        public void ConvertToCurrencyWords_ValidInput_ReturnsExpectedFormattedWords(string input, string expectedWords)
        {
            string actualWords = _conversionService.ConvertToCurrencyWords(input);
            Assert.AreEqual(expectedWords, actualWords);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow("abc")]
        [DataRow("-1.00")]
        public void ConvertToCurrencyWords_InvalidInput_ThrowsArgumentException(string invalidInput)
        {
            Assert.Throws<ArgumentException>(() =>
            {
                return _conversionService.ConvertToCurrencyWords(invalidInput);
            });
        }
    }
}