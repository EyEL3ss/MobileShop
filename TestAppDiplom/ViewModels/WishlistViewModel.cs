using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;

namespace TestAppDiplom.ViewModels
{
    public class WishlistViewModel : BaseViewModel
    {
        private readonly IWishlistService _wishlistService;
        private readonly ICartService _cartService;
        private readonly IUserSessionService _userSessionService;

        private ObservableCollection<Product> _wishlistItems;
        private bool _hasLoaded;

        public WishlistViewModel(IWishlistService wishlistService, ICartService cartService, IUserSessionService userSessionService)
        {
            _wishlistService = wishlistService;
            _cartService = cartService;
            _userSessionService = userSessionService;

            LoadWishlistCommand = new Command(async () => await LoadWishlistAsync());
            RemoveFromWishlistCommand = new Command<Product>(async (product) => await RemoveFromWishlistAsync(product));
            AddToCartCommand = new Command<Product>(async (product) => await AddToCartAsync(product));
            ProductTappedCommand = new Command<Product>(OnProductTapped);
        }

        public ObservableCollection<Product> WishlistItems
        {
            get => _wishlistItems;
            set
            {
                if (SetProperty(ref _wishlistItems, value))
                {
                    OnPropertyChanged(nameof(IsWishlistEmpty));
                    OnPropertyChanged(nameof(WishlistCount));
                }
            }
        }

        public bool IsWishlistEmpty => WishlistItems == null || !WishlistItems.Any();
        public int WishlistCount => WishlistItems?.Count ?? 0;
        public bool HasLoaded => _hasLoaded;

        public ICommand LoadWishlistCommand { get; }
        public ICommand RemoveFromWishlistCommand { get; }
        public ICommand AddToCartCommand { get; }
        public ICommand ProductTappedCommand { get; }

        public async Task LoadWishlistAsync(bool forceReload = false)
        {
            if (IsBusy || (_hasLoaded && !forceReload)) return;

            IsBusy = true;

            try
            {
                if (!_userSessionService.IsAuthenticated)
                {
                    WishlistItems = new ObservableCollection<Product>();
                    _hasLoaded = true;
                    return;
                }

                var items = await _wishlistService.GetWishlistAsync(_userSessionService.CurrentUserId);
                WishlistItems = new ObservableCollection<Product>(items);
                OnPropertyChanged(nameof(IsWishlistEmpty));
                OnPropertyChanged(nameof(WishlistCount));
                _hasLoaded = true;
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Ошибка", $"Не удалось загрузить избранное:{Environment.NewLine}{Environment.NewLine}{GetFullExceptionMessage(ex)}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RemoveFromWishlistAsync(Product product)
        {
            if (product == null) return;

            await _wishlistService.RemoveFromWishlistAsync(_userSessionService.CurrentUserId, product.Id);
            WishlistItems.Remove(product);
            OnPropertyChanged(nameof(IsWishlistEmpty));
            OnPropertyChanged(nameof(WishlistCount));
            await ShowAlertAsync("Избранное", "Товар удален из избранного");
        }

        private async Task AddToCartAsync(Product product)
        {
            if (product == null) return;

            await _cartService.AddToCartAsync(_userSessionService.CurrentUserId, product.Id, null, 1);
            await ShowAlertAsync("Корзина", "Товар добавлен в корзину");
        }

        private async void OnProductTapped(Product product)
        {
            if (product == null) return;
            await Shell.Current.GoToAsync($"productdetail?productId={product.Id}");
        }
    }
}
