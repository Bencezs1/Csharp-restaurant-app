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
    public partial class RegisterViewModel : ViewModelBase
    {
        [ObservableProperty]
        [MaxLength(250, ErrorMessage = "First name is too long")]
        private string _firstName = string.Empty;
        [ObservableProperty]
        [MaxLength(250, ErrorMessage = "Last name is too long")]
        private string _lastName = string.Empty;
        [ObservableProperty]
        [Required(ErrorMessage = "Username is required")]
        [MaxLength(150, ErrorMessage = "Username is too long")]
        [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
        private string _username = string.Empty;
        [ObservableProperty]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Not a valid email address")]
        [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
        private string _email = string.Empty;
        [ObservableProperty]
        [Required(ErrorMessage = "Password is required")]
        [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
        private string _password = string.Empty;

        private readonly INavigationService _navigationService;
        private readonly IUserService _userService;

        public RegisterViewModel(INavigationService navigationService, IUserService userService)
        {
            _navigationService = navigationService;
            _userService = userService;
        }

        [RelayCommand(CanExecute = nameof(CanValidate))]
        private async Task Register()
        {
            try
            {
                var success = await _userService.RegisterUserAsync(FirstName, LastName, Username, Email, Password);

                if (success)
                {
                    _navigationService.NavigateTo<LoginViewModel>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool CanValidate()
        {
            ValidateAllProperties();
            return !HasErrors;
        }
    }
}
