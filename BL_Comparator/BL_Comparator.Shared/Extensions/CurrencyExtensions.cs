using BL_Comparator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BL_Comparator.Shared.Extensions
{
    public static class CurrencyExtensions
    {
        public static string ToCurrency(this decimal amount, Currency currency = Currency.EUR)
        {
            return currency switch
            {
                Currency.EUR => $"{amount.ToString("N2", CultureInfo.GetCultureInfo("fr-BE"))} €",
                Currency.USD => $"${amount.ToString("N2", CultureInfo.GetCultureInfo("en-US"))}",
                Currency.GBP => $"£{amount.ToString("N2", CultureInfo.GetCultureInfo("en-GB"))}",
                _ => $"{amount:N2}"
            };
        }

        public static string GetSymbol(this Currency currency) => currency switch
        {
            Currency.EUR => "€",
            Currency.USD => "$",
            Currency.GBP => "£",
            _ => "€"
        };
    }
}
