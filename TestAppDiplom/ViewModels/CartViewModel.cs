using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;

namespace TestAppDiplom.ViewModels
{
    public class CartViewModel : BaseViewModel
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly IUserSessionService _userSessionService;

        private ObservableCollection<CartItem> _cartItems;
        private decimal _subtotal;
        private decimal _delivery = 0;
        private decimal _total;
        private string _selectedDeliveryMethod = "courier";
        private bool _isCartEmpty;
        public CartViewModel(ICartService cartService, IOrderService orderService, IUserSessionService userSessionService)
        {
            _cartService = cartService;
            _orderService = orderService;
            _userSessionService = userSessionService;

            LoadCartCommand = new Command(async () => await LoadCartAsync());
            RemoveItemCommand = new Command<CartItem>(async (item) => await RemoveItemAsync(item));
            IncreaseQuantityCommand = new Command<CartItem>(async (item) => await UpdateQuantityAsync(item, 1));
            DecreaseQuantityCommand = new Command<CartItem>(async (item) => await UpdateQuantityAsync(item, -1));
            CheckoutCommand = new Command(async () => await CheckoutAsync());
            SelectDeliveryMethodCommand = new Command<string>((method) => SelectedDeliveryMethod = method);
        }

        public ObservableCollection<CartItem> CartItems
        {
            get => _cartItems;
            set
            {
                if (SetProperty(ref _cartItems, value))
                {
                    OnPropertyChanged(nameof(CartTitle));
                }
            }
        }

        public decimal Subtotal
        {
            get => _subtotal;
            set => SetProperty(ref _subtotal, value);
        }

        public decimal Delivery
        {
            get => _delivery;
            set => SetProperty(ref _delivery, value);
        }

        public decimal Total
        {
            get => _total;
            set => SetProperty(ref _total, value);
        }

        public string SelectedDeliveryMethod
        {
            get => _selectedDeliveryMethod;
            set
            {
                SetProperty(ref _selectedDeliveryMethod, value);
                UpdateDeliveryCost();
            }
        }

        public bool IsCartEmpty
        {
            get => _isCartEmpty;
            set => SetProperty(ref _isCartEmpty, value);
        }

        public string CartTitle => IsCartEmpty ? "Корзина пуста" : $"Корзина · {CartItems?.Count ?? 0} товара";

        public ICommand LoadCartCommand { get; }
        public ICommand RemoveItemCommand { get; }
        public ICommand IncreaseQuantityCommand { get; }
        public ICommand DecreaseQuantityCommand { get; }
        public ICommand CheckoutCommand { get; }
        public ICommand SelectDeliveryMethodCommand { get; }

        private async Task LoadCartAsync()
        {
            if (IsBusy) return;

            IsBusy = true;

            try
            {
                var items = await _cartService.GetCartAsync(_userSessionService.CurrentUserId);
                CartItems = new ObservableCollection<CartItem>(items);
                IsCartEmpty = !CartItems.Any();

                await RecalculateTotals();
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Ошибка", $"Не удалось загрузить корзину:{Environment.NewLine}{Environment.NewLine}{GetFullExceptionMessage(ex)}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RemoveItemAsync(CartItem item)
        {
            if (item == null) return;

            var confirm = await Shell.Current.DisplayAlert("Удаление",
                $"Удалить \"{item.Product?.Name}\" из корзины?", "Да", "Нет");

            if (!confirm) return;

            await _cartService.RemoveFromCartAsync(item.Id);
            CartItems.Remove(item);
            IsCartEmpty = !CartItems.Any();
            await RecalculateTotals();
        }

        private async Task UpdateQuantityAsync(CartItem item, int change)
        {
            if (item == null) return;

            int newQuantity = item.Quantity + change;
            if (newQuantity < 1) return;
            if (newQuantity > 99) return;

            await _cartService.UpdateQuantityAsync(item.Id, newQuantity);
            item.Quantity = newQuantity;

            await RecalculateTotals();
        }

        private void UpdateDeliveryCost()
        {
            Delivery = SelectedDeliveryMethod == "courier" ? 500 : 0;
            _ = RecalculateTotals();
        }

        private async Task RecalculateTotals()
        {
            Subtotal = await _cartService.GetCartTotalAsync(_userSessionService.CurrentUserId);
            Total = Subtotal - 0 + Delivery; // Здесь можно добавить скидку
            OnPropertyChanged(nameof(Subtotal));
            OnPropertyChanged(nameof(Delivery));
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(CartTitle));
        }

        private async Task CheckoutAsync()
        {
            if (IsCartEmpty)
            {
                await ShowAlertAsync("Корзина пуста", "Добавьте товары для оформления заказа");
                return;
            }

            try
            {
                var deliveryAddress = SelectedDeliveryMethod == "courier"
                    ? "Адрес будет уточнен при подтверждении"
                    : "Самовывоз";

                var order = await _orderService.CreateOrderAsync(
                    _userSessionService.CurrentUserId,
                    SelectedDeliveryMethod,
                    deliveryAddress,
                    DateTime.Now.AddDays(1),
                    "10:00-18:00",
                    "cash");

                await ShowAlertAsync("Заказ оформлен", $"Номер заказа: {order.OrderNumber}");
                await LoadCartAsync();
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Ошибка", $"Не удалось оформить заказ:{Environment.NewLine}{Environment.NewLine}{GetFullExceptionMessage(ex)}");
            }
        }
    }
}
