using BL_Comparator.Shared.DTOs.Products;

namespace BL_Comparator.Client.Services
{
    public class ComparisonStateService
    {
        private readonly List<ProductListItemDto> _selectedProducts = [];
        public const int MaxItems = 5;

        public event Action? OnChange;

        public IReadOnlyList<ProductListItemDto> SelectedProducts => _selectedProducts.AsReadOnly();
        public int TargetQuantity { get; private set; } = 1;

        public bool IsSelected(int productId) => _selectedProducts.Any(p => p.Id == productId);

        public bool ToggleProduct(ProductListItemDto product)
        {
            var existing = _selectedProducts.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                _selectedProducts.Remove(existing);
                NotifyStateChanged();
                return true;
            }

            if (_selectedProducts.Count >= MaxItems)
                return false;

            _selectedProducts.Add(product);
            NotifyStateChanged();
            return true;
        }

        public void RemoveProduct(int productId)
        {
            var existing = _selectedProducts.FirstOrDefault(p => p.Id == productId);
            if (existing != null)
            {
                _selectedProducts.Remove(existing);
                NotifyStateChanged();
            }
        }

        public void SetTargetQuantity(int quantity)
        {
            TargetQuantity = Math.Max(1, quantity);
            NotifyStateChanged();
        }

        public void Clear()
        {
            _selectedProducts.Clear();
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
