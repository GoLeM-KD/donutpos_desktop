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
    using System.Diagnostics;

    public partial class DashboardWindow : Window
    {

        private readonly ISessionRefreshService _sessionRefreshService;



        public DashboardWindow(TopBar topBar, DashboardHome dashboardHome, ISessionRefreshService sessionRefreshService)
        {
            InitializeComponent();
            TopBarHost.Content = topBar;
            Workspace.Children.Add(dashboardHome);
            _sessionRefreshService = sessionRefreshService;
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
