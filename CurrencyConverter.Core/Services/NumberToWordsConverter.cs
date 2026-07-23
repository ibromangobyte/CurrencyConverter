using CurrencyConverter.Core;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Core.Interfaces.Helpers;
using System.Collections.Generic;
using System.Text;

namespace CurrencyConverter.Core.Services
{
    public class NumberToWordsConverter : INumberToWordsConverter
    {
        public string ConvertToWords(long number)
        {
            if (number == 0) return Constants.NumberWords.Zero;

            var builder = new NumberWordBuilder();
            int scaleIndex = 0;
            long tempNumber = number;

            var chunks = new Stack<string>();

            while (tempNumber > 0)
            {
                int chunk = (int)(tempNumber % Constants.NumericLimits.ChunkDivisor);
                if (chunk > 0)
                {
                    string chunkText = ConvertThreeDigitChunk(chunk);
                    if (!string.IsNullOrEmpty(Constants.NumberWords.ScaleNames[scaleIndex]))
                    {
                        chunkText += " " + Constants.NumberWords.ScaleNames[scaleIndex];
                    }
                    chunks.Push(chunkText);
                }
                tempNumber /= Constants.NumericLimits.ChunkDivisor;
                scaleIndex++;
            }

            while (chunks.Count > 0)
            {
                builder.AppendChunk(chunks.Pop());
            }

            return builder.Build();
        }

        private string ConvertThreeDigitChunk(int number)
        {
            var sb = new StringBuilder();
            int hundreds = number / Constants.NumericLimits.HundredsDivisor;
            int remainder = number % Constants.NumericLimits.HundredsDivisor;

            if (hundreds > 0)
            {
                sb.Append(Constants.NumberWords.Units[hundreds])
                  .Append(" ")
                  .Append(Constants.NumberWords.Hundred);

                if (remainder > 0)
                {
                    sb.Append(" ").Append(Constants.NumberWords.And).Append(" ");
                }
            }

            if (remainder > 0)
            {
                // Values 1 through 19 map directly to Units array (e.g., ONE ... NINETEEN)
                if (remainder < 20)
                {
                    sb.Append(Constants.NumberWords.Units[remainder]);
                }
                else
                {
                    int tens = remainder / Constants.NumericLimits.TensDivisor;
                    int units = remainder % Constants.NumericLimits.TensDivisor;

                    sb.Append(Constants.NumberWords.Tens[tens]);
                    if (units > 0)
                    {
                        sb.Append("-").Append(Constants.NumberWords.Units[units]);
                    }
                }
            }

            return sb.ToString();
        }
    }
}