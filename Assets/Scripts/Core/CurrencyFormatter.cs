using System;

namespace IronOdyssey.Core
{
    public static class CurrencyFormatter
    {
        private static readonly string[] Suffixes = { "", "K", "M", "B", "T", "aa", "ab", "ac" };

        public static string Format(double value)
        {
            if (value < 1000) return Math.Floor(value).ToString("N0");

            int suffixIndex = 0;
            while (value >= 1000 && suffixIndex < Suffixes.Length - 1)
            {
                value /= 1000d;
                suffixIndex++;
            }

            return $"{value:0.##}{Suffixes[suffixIndex]}";
        }
    }
}
