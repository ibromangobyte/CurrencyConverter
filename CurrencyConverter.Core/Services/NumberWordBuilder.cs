using System.Collections.Generic;
using CurrencyConverter.Core;

namespace CurrencyConverter.Core.Services
{
    /// <summary>
    /// Provides a fluent builder interface for accumulating and constructing composite text representations of numbers from individual word chunks.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This class implements a variation of the <b>Builder Design Pattern</b> to encapsulate the state and formatting rules 
    /// required when assembling multi-part numerical word strings (e.g., combining scale terms like "ONE MILLION" and "TWO HUNDRED").
    /// </para>
    /// <para>
    /// By centralising whitespace sanitisation and delimiter joining, it prevents formatting errors such as leading, trailing, or duplicate spaces.
    /// </para>
    /// </remarks>
    public class NumberWordBuilder
    {
        /// <summary>
        /// Internal collection holding trimmed textual chunks prior to final string assembly.
        /// </summary>
        private readonly List<string> _parts = new List<string>();

        /// <summary>
        /// Appends a non-empty textual chunk to the internal sequence after trimming surrounding whitespace.
        /// </summary>
        /// <param name="chunk">The word chunk or scale string to append (e.g., "ONE HUNDRED" or "THOUSAND").</param>
        /// <returns>
        /// The current instance of <see cref="NumberWordBuilder"/> to enable method chaining (fluent interface pattern).
        /// </returns>
        /// <remarks>
        /// If <paramref name="chunk"/> is <c>null</c>, empty, or consists solely of whitespace, it will be ignored to preserve word formatting integrity.
        /// </remarks>
        public NumberWordBuilder AppendChunk(string chunk)
        {
            if (!string.IsNullOrWhiteSpace(chunk))
            {
                _parts.Add(chunk.Trim());
            }
            return this;
        }

        /// <summary>
        /// Concatenates all accumulated chunks into a single formatted string, separated by the domain space delimiter.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> representing the concatenated word chunks separated by <see cref="Constants.Formatting.SpaceSeparator"/>.
        /// If no valid chunks were appended, an empty string is returned.
        /// </returns>
        public string Build()
        {
            return string.Join(Constants.Formatting.SpaceSeparator, _parts);
        }
    }
}