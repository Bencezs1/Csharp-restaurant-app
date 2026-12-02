using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Restaurant.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Restaurant.ViewModels
{
    public partial class LoginViewModel : ViewModelBase
    {
        [ObservableProperty]
        [Required(ErrorMessage = "Username is required")]
        [NotifyCanExecuteChangedFor(nameof(NavigateToHomeCommand))]
        private string _username = String.Empty;

        [ObservableProperty]
        [Required(ErrorMessage = "Password is required")]
        [NotifyCanExecuteChangedFor(nameof(NavigateToHomeCommand))]
        private string _password = String.Empty;

        private readonly INavigationService _navigationService;
        private readonly IUserService _userService;
        private readonly IUserSession _session;

        public LoginViewModel(INavigationService navigationService, IUserService userService, IUserSession session)
        {
            _navigationService = navigationService;
            _userService = userService;
            _session = session;
        }

        [RelayCommand(CanExecute = nameof(CanValidate))]
        private async Task NavigateToHome()
        {
            try
            {
                var user = await _userService.LoginUserAsync(Username, Password);
                if (user == null)
                {
                    throw new Exception("Username or password is incorrect");
                }
                _session.SignIn(user);
                _navigationService.NavigateTo<HomeViewModel>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        [RelayCommand]
        private void NavigateToRegister()
        {
            _navigationService.NavigateTo<RegisterViewModel>();
        }

        private bool CanValidate()
        {
            ValidateAllProperties();
            return !HasErrors;
        }
    }

}
