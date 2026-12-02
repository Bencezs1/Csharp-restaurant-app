using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Restaurant.Models;
using Restaurant.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Restaurant.ViewModels
{
    public partial class CartViewModel : ViewModelBase
    {
        private readonly ICartService _cartService;
        private readonly ICartItemService _cartItemService;
        private readonly IUserSession _session;
        public User CurrentUser { get; }

        [ObservableProperty]
        private ObservableCollection<CartItem> _cart;

        [ObservableProperty]
        private decimal _price;
        public CartViewModel(ICartItemService cartItemService, IUserSession session, ICartService cartService)
        {
            _cartItemService = cartItemService;
            _session = session;
            _cartService = cartService;
            CurrentUser = _session.CurrentUser;

            _ = LoadCartAsync();
        }

        private async Task LoadCartAsync()
        {
            try
            {
                var cart = await _cartService.GetCart(CurrentUser.Cart.Id);
                if (cart != null)
                {
                    Cart = new ObservableCollection<CartItem>(cart.Items);
                    Price = cart.Price;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load the cart:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private async Task RemoveFromCart(CartItem item)
        {

            var success = await _cartItemService.DeleteItemFromCart(item);

            if (success)
            {

                MessageBox.Show("Good");
                await LoadCartAsync();
            }
            else
            {
                MessageBox.Show("Bad");
            }
        }
    }
}
