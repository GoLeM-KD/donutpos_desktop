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
namespace DonutPos.Desktop
{
    /// <summary>
    /// Interaction logic for DashboardWindow.xaml
    /// </summary>
     using DonutPos.Desktop.Controls;
    using DonutPos.Desktop.Views;

    public partial class DashboardWindow : Window
    {
        public DashboardWindow(TopBar topBar, DashboardHome dashboardHome)
        {
            InitializeComponent();
            TopBarHost.Content = topBar;
            Workspace.Children.Add(dashboardHome);
        }
    }
}
