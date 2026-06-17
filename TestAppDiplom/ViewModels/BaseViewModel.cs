using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace TestAppDiplom.ViewModels
{
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        private bool _isBusy;
        private string _title;

        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected async Task ShowAlertAsync(string title, string message)
        {
            await Shell.Current.DisplayAlert(title, message, "OK");
        }

        protected string GetFullExceptionMessage(Exception exception)
        {
            var messages = new List<string>();
            var current = exception;

            while (current != null)
            {
                if (!string.IsNullOrWhiteSpace(current.Message))
                {
                    messages.Add(current.Message);
                }

                current = current.InnerException;
            }

            return string.Join(Environment.NewLine + Environment.NewLine, messages.Distinct());
        }

        protected bool IsDatabaseAccessIssue(Exception exception)
        {
            var message = GetFullExceptionMessage(exception);

            return message.Contains("Access denied for user", StringComparison.OrdinalIgnoreCase) ||
                   message.Contains("Unable to connect", StringComparison.OrdinalIgnoreCase) ||
                   message.Contains("maximum number of retries", StringComparison.OrdinalIgnoreCase) ||
                   message.Contains("transient failure", StringComparison.OrdinalIgnoreCase);
        }
    }
}
