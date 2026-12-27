
using DonutPos.Application.Services;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace DonutPos.Desktop.Controls
{
    public partial class TopBar : UserControl, INotifyPropertyChanged
    {
        private readonly CurrentUserService _currentUser;
        private readonly CurrentCompanyService _currentCompany;
        private readonly DispatcherTimer _timer;

        private string _currentDate = "";
        private string _currentTime = "";

        public string? Username => _currentUser.Username;

        public string? BusinessName => _currentCompany.BusinessName;

        public string CurrentDate
        {
            get => _currentDate;
            set
            {
                if (_currentDate == value) return;

                _currentDate = value;
                OnPropertyChanged();
            }
        }

        public string CurrentTime
        {
            get => _currentTime;
            set
            {
                if (_currentTime == value) return;

                _currentTime = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        public TopBar(
            CurrentUserService currentUser,
            CurrentCompanyService currentCompany)
        {
            InitializeComponent();

            _currentUser = currentUser;
            _currentCompany = currentCompany;

            _currentUser.PropertyChanged += CurrentUser_PropertyChanged;
            _currentCompany.PropertyChanged += CurrentCompany_PropertyChanged;

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _timer.Tick += Timer_Tick;
            _timer.Start();

            UpdateDateTime();

            DataContext = this;
        }

        private void CurrentUser_PropertyChanged(
            object? sender,
            PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(CurrentUserService.Username))
            {
                OnPropertyChanged(nameof(Username));
            }
        }

        private void CurrentCompany_PropertyChanged(
            object? sender,
            PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(CurrentCompanyService.BusinessName))
            {
                OnPropertyChanged(nameof(BusinessName));
            }
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void UpdateDateTime()
        {
            var now = DateTime.Now;

            CurrentDate = now.ToString("dd MMMM yyyy");
            CurrentTime = now.ToString("HH:mm:ss");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}
