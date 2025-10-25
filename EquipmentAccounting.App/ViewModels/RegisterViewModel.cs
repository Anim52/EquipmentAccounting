using EquipmentAccounting.App.Command;
using EquipmentAccounting.App.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace EquipmentAccounting.App.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly UserService _userService;

        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _message = string.Empty;
        private bool _isBusy;

        public string Username
        {
            get => _username;
            set => Set(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => Set(ref _password, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => Set(ref _confirmPassword, value);
        }

        public string Message
        {
            get => _message;
            set => Set(ref _message, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            set => Set(ref _isBusy, value);
        }

        public ICommand RegisterCommand { get; }
        public ICommand ClearCommand { get; }

        // Событие успешной регистрации — UI может перейти на экран логина или автоматически залогинить
        public event Action? RegistrationSucceeded;

        public RegisterViewModel(UserService userService)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
            RegisterCommand = new RelayCommand(async _ => await RegisterAsync(), _ => !IsBusy);
            ClearCommand = new RelayCommand(_ => Clear());
        }

        private void Clear()
        {
            Username = string.Empty;
            Password = string.Empty;
            ConfirmPassword = string.Empty;
            Message = string.Empty;
        }

        private async Task RegisterAsync()
        {
            try
            {
                IsBusy = true;
                Message = string.Empty;

                if (string.IsNullOrWhiteSpace(Username) ||
                    string.IsNullOrWhiteSpace(Password) ||
                    string.IsNullOrWhiteSpace(ConfirmPassword))
                {
                    Message = "Все поля обязательны.";
                    return;
                }

                if (Password != ConfirmPassword)
                {
                    Message = "Пароли не совпадают.";
                    return;
                }

                var (success, error) = await _userService.RegisterAsync(Username, Password);
                if (success)
                {
                    Message = "Регистрация успешна.";
                    RegistrationSucceeded?.Invoke();
                }
                else
                {
                    Message = error ?? "Не удалось зарегистрировать пользователя.";
                }
            }
            catch (Exception ex)
            {
                Message = "Ошибка регистрации: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
