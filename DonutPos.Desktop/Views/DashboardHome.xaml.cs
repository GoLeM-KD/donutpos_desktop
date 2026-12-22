
using DonutPos.Application.Services;
using DonutPos.Desktop.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace DonutPos.Desktop.Views
{
    public partial class DashboardHome : UserControl
    {
        private readonly CurrentUserService _currentUser;
        public event Action<string>? ModuleSelected;
        public ObservableCollection<DashboardModule> Modules { get; }
            = new();

        public DashboardHome(CurrentUserService currentUser)
        {
            InitializeComponent();

            _currentUser = currentUser;

            DataContext = this;

            _currentUser.PropertyChanged += CurrentUser_PropertyChanged;

            LoadModules();
        }

        private void CurrentUser_PropertyChanged(
            object? sender,
            PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(CurrentUserService.Invo):
                case nameof(CurrentUserService.Grn):
                case nameof(CurrentUserService.SettleCredits):
                case nameof(CurrentUserService.AddCus):
                case nameof(CurrentUserService.AddSup):
                case nameof(CurrentUserService.AddItem):
                case nameof(CurrentUserService.ChangeItem):
                case nameof(CurrentUserService.HandleUsers):

                    LoadModules();
                    break;
            }
        }


        private void ModuleButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.Tag is string pageKey)
            {
                ModuleSelected?.Invoke(pageKey);
            }
        }




        private void LoadModules()
        {
            Modules.Clear();

            if (_currentUser.Invo)
                AddModule("Invoice", "Billing POS", "▣", "Invoice");

            if (_currentUser.Grn)
                AddModule("GRN", "Receive stock", "▤", "GRN");

            if (_currentUser.SettleCredits)
                AddModule("Credits", "Settlements", "◷", "Credits");

            if (_currentUser.AddCus)
                AddModule("Customers", "Directory", "♙", "Customers");

            if (_currentUser.AddSup)
                AddModule("Suppliers", "Vendors", "♧", "Suppliers");

            if (_currentUser.AddItem || _currentUser.ChangeItem)
                AddModule("Items", "Inventory", "▦", "Items");

            if (_currentUser.HandleUsers)
                AddModule("Settings", "User management", "⚙", "Settings");
        }

        private void AddModule(
            string title,
            string description,
            string icon,
            string pageKey)
        {
            Modules.Add(new DashboardModule
            {
                Title = title,
                Description = description,
                Icon = icon,
                PageKey = pageKey
            });
        }
    }
}
