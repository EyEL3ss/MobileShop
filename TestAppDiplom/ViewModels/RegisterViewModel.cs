using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Input;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;

namespace TestAppDiplom.ViewModels
{
    public class RegisterViewModel : INotifyPropertyChanged
    {
        private readonly IUserService _userService;

        private string _email;
        private string _phone;
        private string _passwordhash;
        private string _confirmPasswordhash;
        private string _firstName;
        private string _lastName;
        private bool _isTermsAccepted;
        private bool _isLoading;
        private string _errorMessage;

        public RegisterViewModel(IUserService userService)
        {
            _userService = userService;
            RegisterCommand = new Command(async () => await RegisterAsync());
            NavigateToLoginCommand = new Command(async () => await NavigateToLoginAsync());
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
                ClearError();
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                _phone = value;
                OnPropertyChanged();
                ClearError();
            }
        }

        public string PasswordHash
        {
            get => _passwordhash;
            set
            {
                _passwordhash = value;
                OnPropertyChanged();
                ClearError();
            }
        }

        public string ConfirmPasswordHash
        {
            get => _confirmPasswordhash;
            set
            {
                _confirmPasswordhash = value;
                OnPropertyChanged();
                ClearError();
            }
        }

        public string FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value;
                OnPropertyChanged();
                ClearError();
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                _lastName = value;
                OnPropertyChanged();
                ClearError();
            }
        }

        public bool IsTermsAccepted
        {
            get => _isTermsAccepted;
            set
            {
                _isTermsAccepted = value;
                OnPropertyChanged();
                ClearError();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand RegisterCommand { get; }
        public ICommand NavigateToLoginCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void ClearError()
        {
            ErrorMessage = string.Empty;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "Введите адрес электронной почты";
                return false;
            }

            if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ErrorMessage = "Введите корректный адрес электронной почты";
                return false;
            }

            if (string.IsNullOrWhiteSpace(Phone))
            {
                ErrorMessage = "Введите номер телефона";
                return false;
            }

            var cleanedPhone = Regex.Replace(Phone, @"[^\d+]", "");
            if (cleanedPhone.Length < 10)
            {
                ErrorMessage = "Введите корректный номер телефона (не менее 10 цифр)";
                return false;
            }

            if (string.IsNullOrWhiteSpace(FirstName))
            {
                ErrorMessage = "Введите ваше имя";
                return false;
            }

            if (FirstName.Length < 2)
            {
                ErrorMessage = "Имя должно содержать не менее 2 символов";
                return false;
            }

            if (string.IsNullOrWhiteSpace(PasswordHash))
            {
                ErrorMessage = "Введите пароль";
                return false;
            }

            if (PasswordHash.Length < 6)
            {
                ErrorMessage = "Пароль должен содержать не менее 6 символов";
                return false;
            }

            if (PasswordHash != ConfirmPasswordHash)
            {
                ErrorMessage = "Пароли не совпадают";
                return false;
            }

            if (!IsTermsAccepted)
            {
                ErrorMessage = "Необходимо согласиться с условиями использования";
                return false;
            }

            return true;
        }

        private async Task RegisterAsync()
        {
            if (!ValidateInputs())
                return;

            IsLoading = true;

            try
            {
                var loginExists = await _userService.IsLoginExistsAsync(Email);
                if (loginExists)
                {
                    ErrorMessage = "Пользователь с таким Email или номером телефона уже существует";
                    IsLoading = false;
                    return;
                }

                var newUser = new User
                {
                    Email = Email,
                    Phone = Phone,
                    PasswordHash = PasswordHash,
                    FirstName = FirstName,
                    LastName = LastName ?? string.Empty,
                    Role = "customer",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createdUser = await _userService.RegisterAsync(newUser, PasswordHash);

                if (createdUser != null && createdUser.Id > 0)
                {
                    await Shell.Current.DisplayAlert(
                        "Регистрация успешна",
                        "Ваш аккаунт создан! Теперь вы можете войти.",
                        "OK");

                    await Shell.Current.GoToAsync("///login");
                }
                else
                {
                    ErrorMessage = "Не удалось создать аккаунт. Попробуйте позже.";
                }
            }
            catch (DbException dbEx)
            {
                ErrorMessage = $"Ошибка базы данных: {dbEx.Message}";
            }
            catch (InvalidOperationException opEx)
            {
                ErrorMessage = opEx.Message;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Произошла неожиданная ошибка: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task NavigateToLoginAsync()
        {
            await Shell.Current.GoToAsync("///login");
        }
    }
}
