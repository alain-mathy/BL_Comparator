using BL_Comparator.Shared.Enums;

namespace BL_Comparator.Client.Services
{
    public class CurrencyStateService
    {
        public Currency CurrentCurrency { get; private set; } = Currency.EUR;

        public event Action? OnChange;

        public void SetCurrency(Currency currency)
        {
            if (CurrentCurrency != currency)
            {
                CurrentCurrency = currency;
                OnChange?.Invoke();
            }
        }
    }
}
