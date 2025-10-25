using EquipmentAccounting.App.Command;
using EquipmentAccounting.App.Services;
using EquipmentAccounting.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace EquipmentAccounting.App.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;

        private string _username = string.Empty;
        private string _password = string.Empty; // для удобства; в UI может храниться иначе
        private string _error = string.Empty;
        private bool _isBusy;

        public string Username
        {
            get => _username;
            set => Set(ref _username, value);
        }

        // В Avalonia биндинг к PasswordBox напрямую может быть неудобен;
        // см. замечание ниже про передачу пароля из кода-вида.
        public string Password
        {
            get => _password;
            set => Set(ref _password, value);
        }

        public string Error
        {
            get => _error;
            set => Set(ref _error, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            set => Set(ref _isBusy, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand ClearCommand { get; }

        // Событие успешного логина — UI подпишется и сделает навигацию
        public event Action<User>? LoginSucceeded;

        public LoginViewModel(AuthService authService)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            LoginCommand = new RelayCommand(async _ => await LoginAsync(), _ => !IsBusy);
            ClearCommand = new RelayCommand(_ => Clear());
        }

        private void Clear()
        {
            Username = string.Empty;
            Password = string.Empty;
            Error = string.Empty;
        }

        private async Task LoginAsync()
        {
            try
            {
                IsBusy = true;
                Error = string.Empty;

                var user = await _authService.AuthenticateAsync(Username, Password);
                if (user == null)
                {
                    Error = "Неверное имя пользователя или пароль.";
                }
                else
                {
                    // уведомляем UI, чтобы перейти дальше
                    LoginSucceeded?.Invoke(user);
                }
            }
            catch (Exception ex)
            {
                // логировать при необходимости
                Error = "Ошибка при попытке входа: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
