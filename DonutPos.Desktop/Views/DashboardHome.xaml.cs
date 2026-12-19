
using DonutPos.Application.Services;
using DonutPos.Desktop.Models;
using System.Collections.ObjectModel;
using System.Windows.Controls;

namespace DonutPos.Desktop.Views
{
    public partial class DashboardHome : UserControl
    {
        public ObservableCollection<DashboardModule> Modules { get; }
            = new();

        public DashboardHome(CurrentUserService currentUser)
        {
            InitializeComponent();

            LoadModules(currentUser);

            DataContext = this;
        }

        private void LoadModules(CurrentUserService user)
        {
            if (user.Invo)
                AddModule("Invoice", "Billing POS", "▣", "Invoice");

            if (user.Grn)
                AddModule("GRN", "Receive stock", "▤", "GRN");

            if (user.SettleCredits)
                AddModule("Credits", "Settlements", "◷", "Credits");

            if (user.AddCus)
                AddModule("Customers", "Directory", "♙", "Customers");

            if (user.AddSup)
                AddModule("Suppliers", "Vendors", "♧", "Suppliers");

            if (user.AddItem || user.ChangeItem)
                AddModule("Items", "Inventory", "▦", "Items");

            if (user.HandleUsers)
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
