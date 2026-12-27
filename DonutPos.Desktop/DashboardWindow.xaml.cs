using DonutPos.Desktop.Controls;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DonutPos.Application.Interfaces;
using System.Windows.Input;
namespace DonutPos.Desktop
{
    /// <summary>
    /// Interaction logic for DashboardWindow.xaml
    /// </summary>
     using DonutPos.Desktop.Controls;
    using DonutPos.Desktop.Views;
    using DonutPos.Infrastructure.Services;
    using System.Diagnostics;

    public partial class DashboardWindow : Window
    {

        private readonly ISessionRefreshService _sessionRefreshService;
        private readonly DashboardHome _dashboardHome;
        private readonly InventoryView _inventoryView;
    

        public DashboardWindow(
        TopBar topBar,
        DashboardHome dashboardHome,
        InventoryView inventoryView,
        ISessionRefreshService sessionRefreshService
         )
        {
            InitializeComponent();

            TopBarHost.Content = topBar;

            _dashboardHome = dashboardHome;
            _inventoryView = inventoryView;
            _sessionRefreshService = sessionRefreshService;

            _dashboardHome.ModuleSelected += DashboardHome_ModuleSelected;

            Workspace.Children.Add(_dashboardHome);
        }


        private void DashboardHome_ModuleSelected(string pageKey)
        {
            Workspace.Children.Clear();

            switch (pageKey)
            {
                case "Items":
                    Workspace.Children.Add(_inventoryView);
                    break;

                default:
                    Workspace.Children.Add(_dashboardHome);
                    break;
            }
        }



        //ctrl+r to refresh data
        private async void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.R &&
                (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                e.Handled = true;

                var result = await _sessionRefreshService.RefreshAsync();

                if (result.Success)
                {
                   Debug.WriteLine("Session refreshed successfully.");
                }
                else
                {
                    MessageBox.Show(
                        result.ErrorMessage ?? "Could not refresh session.",
                        "Refresh Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
        }
    }
}
