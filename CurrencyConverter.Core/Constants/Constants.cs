namespace CurrencyConverter.Core
{
    // [SRP] Single Responsibility Principle: Central repository for all domain literals, limits, and regex definitions.
    public static class Constants
    {
        public static class RegexPatterns
        {
            public const string CurrencyFormatPattern = @"^\d+(\.\d{1,2})?$";
        }

        public static class NumericLimits
        {
            public const decimal MinimumSupportedAmount = 0.00m;
            public const decimal MaximumSupportedAmount = 999_999_999_999.99m;
            public const int FractionalScaleFactor = 100;
            public const long ChunkDivisor = 1000;
            public const int HundredsDivisor = 100;
            public const int TensDivisor = 10;
            public const int TeenThreshold = 20;
        }

        public static class CurrencyCodes
        {
            public const string Usd = "USD";
        }

        public static class ValidationMessages
        {
            public const string EmptyInput = "Input cannot be empty.";
            public const string InvalidFormat = "Invalid numeric format. Expected format: '123' or '123.45' (up to two decimal places).";
            public const string OutOfRange = "Value is out of supported range (0 to 999,999,999,999.99).";
        }

        public static class FormatterExceptions
        {
            public const string UnsupportedCurrencyFormat = "Currency code '{0}' is not supported.";
        }

        public static class Formatting
        {
            public const string SpaceSeparator = " ";
        }

        public static class NumberWords
        {
            public const string Zero = "ZERO";
            public const string Hundred = "HUNDRED";
            public const string And = "AND";

            public static readonly string[] Units = {
                "ZERO", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE",
                "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN",
                "SEVENTEEN", "EIGHTEEN", "NINETEEN"
            };

            public static readonly string[] Tens = {
                "", "", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY"
            };

            public static readonly string[] ScaleNames = {
                "", "THOUSAND", "MILLION", "BILLION"
            };
        }

        public static class UsdLabels
        {
            public const string DollarSingular = "DOLLAR";
            public const string DollarPlural = "DOLLARS";
            public const string CentSingular = "CENT";
            public const string CentPlural = "CENTS";
            public const string AndSeparator = "AND";
        }
    }
}