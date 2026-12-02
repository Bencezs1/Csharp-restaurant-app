using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Restaurant.Models;
using Restaurant.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Restaurant.ViewModels
{
    public partial class BrowseViewModel : ViewModelBase
    {
        private readonly IUserSession _session;
        private readonly ICartItemService _cartItemService;
        private readonly IMealService _mealService;
        private readonly ICartService _cartService;

        [ObservableProperty]
        private ObservableCollection<Meal> _meals = new ObservableCollection<Meal>();

        [ObservableProperty]
        private User _currentUser;


        private int quantity = 5;

        public BrowseViewModel(IUserSession session, ICartItemService cartItemService, IMealService mealService, ICartService cartService)
        {
            _session = session;
            _cartItemService = cartItemService;
            _mealService = mealService;
            _cartService = cartService;
            CurrentUser = _session.CurrentUser;
            _ = LoadMealsAsync();

        }

        private async Task LoadMealsAsync()
        {
            try
            {
                var meals = await _mealService.GetAllAsync();
                Meals = new ObservableCollection<Meal>(meals);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load the menu:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }   

        [RelayCommand]
        private async Task AddToCart(Meal meal)
        {
            var item = new CartItem
            {
                CartId = CurrentUser.Cart.Id,
                MealId = meal.Id,
                Quantity = quantity
            };

            var success = await _cartItemService.AddItemToCart(item);

            if (success)
            {

                MessageBox.Show("Good");
            }
            else
            {
                MessageBox.Show("Bad");
            }
        }


    }
}
