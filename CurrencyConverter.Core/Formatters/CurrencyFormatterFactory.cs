using System;
using System.Collections.Generic;
using CurrencyConverter.Core;
using CurrencyConverter.Core.Interfaces;

namespace CurrencyConverter.Core.Formatters
{
    /// <summary>
    /// Factory service responsible for managing and resolving registered <see cref="ICurrencyFormatter"/> strategy instances.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Implements the <b>Factory Design Pattern</b> to decouple client code from the concrete instantiation and lookup logic of currency formatters.
    /// </para>
    /// <para>
    /// Injected currency strategies are stored in a case-insensitive lookup dictionary using <see cref="StringComparer.OrdinalIgnoreCase"/>, 
    /// ensuring flexible resolution of currency ISO codes regardless of casing (e.g., "USD" vs "usd").
    /// </para>
    /// </remarks>
    public class CurrencyFormatterFactory : ICurrencyFormatterFactory
    {
        /// <summary>
        /// Internal lookup registry mapping ISO currency code strings to their corresponding strategy instances.
        /// </summary>
        private readonly IDictionary<string, ICurrencyFormatter> _formatters;

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyFormatterFactory"/> class.
        /// </summary>
        /// <param name="formatters">
        /// An enumerable collection of registered currency formatters injected via the Dependency Injection container.
        /// </param>
        /// <remarks>
        /// Populates the internal registry by iterating over all registered <see cref="ICurrencyFormatter"/> implementations 
        /// and indexing them by their <see cref="ICurrencyFormatter.CurrencyCode"/> property.
        /// </remarks>
        public CurrencyFormatterFactory(IEnumerable<ICurrencyFormatter> formatters)
        {
            _formatters = new Dictionary<string, ICurrencyFormatter>(StringComparer.OrdinalIgnoreCase);
            foreach (var formatter in formatters)
            {
                _formatters[formatter.CurrencyCode] = formatter;
            }
        }

        /// <summary>
        /// Resolves and retrieves the appropriate <see cref="ICurrencyFormatter"/> strategy for a given ISO currency code.
        /// </summary>
        /// <param name="currencyCode">
        /// The ISO currency code associated with the desired formatter strategy (e.g., "USD").
        /// </param>
        /// <returns>
        /// The concrete <see cref="ICurrencyFormatter"/> instance configured for the specified currency code.
        /// </returns>
        /// <exception cref="NotSupportedException">
        /// Thrown when the requested <paramref name="currencyCode"/> is not registered within the internal lookup dictionary.
        /// </exception>
        public ICurrencyFormatter GetFormatter(string currencyCode)
        {
            if (_formatters.TryGetValue(currencyCode, out var formatter))
            {
                return formatter;
            }

            throw new NotSupportedException(
                string.Format(Constants.FormatterExceptions.UnsupportedCurrencyFormat, currencyCode)
            );
        }
    }
}