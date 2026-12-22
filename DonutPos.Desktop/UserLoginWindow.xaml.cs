
using DonutPos.Application.Interfaces;
using DonutPos.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Input;
namespace DonutPos.Desktop;

using DonutPos.Desktop.Views;
using System.Windows.Controls;

public partial class UserLoginWindow : Window
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IUserLoginService _userLoginService;
    private readonly CurrentUserService _currentUser;
    private readonly CurrentCompanyService _currentCompany;
    public UserLoginWindow(IUserLoginService userLoginService, CurrentUserService currentUser, CurrentCompanyService currentCompany, IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _userLoginService = userLoginService;
        _currentUser = currentUser;
        _currentCompany = currentCompany;
        DataContext = _currentCompany;
        _serviceProvider = serviceProvider;
    }


    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
        {
            DragMove();
        }
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }







    private bool isUpdatingPassword = false;

    //  password change - hidden
    private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (isUpdatingPassword) return;

        PasswordPlaceholder.Visibility =
            string.IsNullOrEmpty(PasswordInput.Password)
            ? Visibility.Visible
            : Visibility.Collapsed;

        isUpdatingPassword = true;
        VisiblePasswordInput.Text = PasswordInput.Password;
        isUpdatingPassword = false;
    }

    // password change - visible
    private void VisiblePasswordInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (isUpdatingPassword) return;

        PasswordPlaceholder.Visibility =
            string.IsNullOrEmpty(VisiblePasswordInput.Text)
            ? Visibility.Visible
            : Visibility.Collapsed;

        isUpdatingPassword = true;
        PasswordInput.Password = VisiblePasswordInput.Text;
        isUpdatingPassword = false;
    }

    // show hide password
    private void TogglePasswordButton_Click(object sender, RoutedEventArgs e)
    {
        if (PasswordInput.Visibility == Visibility.Visible)
        {
            VisiblePasswordInput.Text = PasswordInput.Password;

            PasswordInput.Visibility = Visibility.Collapsed;
            VisiblePasswordInput.Visibility = Visibility.Visible;

            TogglePasswordButton.Content = "Hide";

            VisiblePasswordInput.Focus();
            VisiblePasswordInput.CaretIndex = VisiblePasswordInput.Text.Length;
        }
        else
        {
            PasswordInput.Password = VisiblePasswordInput.Text;

            VisiblePasswordInput.Visibility = Visibility.Collapsed;
            PasswordInput.Visibility = Visibility.Visible;

            TogglePasswordButton.Content = "Show";

            PasswordInput.Focus();
        }
    }


    // enter key nav
    private void UsernameTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            PasswordInput.Focus();
        }
    }

    private void PasswordInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            LoginButton.RaiseEvent(
                new RoutedEventArgs(
                    System.Windows.Controls.Primitives.ButtonBase.ClickEvent
                )
            );
        }
    }

    private void VisiblePasswordInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            LoginButton.RaiseEvent(
                new RoutedEventArgs(
                    System.Windows.Controls.Primitives.ButtonBase.ClickEvent
                )
            );
        }
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string username = UsernameTextBox.Text.Trim();
        string password = PasswordInput.Password;

        ErrorMessage.Text = "";

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            ErrorMessage.Text = "Please enter your username and password.";
            return;
        }

        try
        {
            LoginButton.IsEnabled = false;
            LoginButton.Content = "Logging in...";

            var result = await _userLoginService.LoginAsync(
                username,
                password);

            if (result.Success)
            {

                _currentUser.SetCurrentUser(result);

              

                MessageBox.Show(
                    $"Welcome, {result.Username}!",
                    "Login Successful",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                var dashboardWindow =
      _serviceProvider.GetRequiredService<DashboardWindow>();

                System.Windows.Application.Current.MainWindow = dashboardWindow;
                dashboardWindow.Show();

                this.Close();

            }
            else
            {
                ErrorMessage.Text = result.ErrorMessage
                    ?? "Login failed.";
            }
        }
        catch (Exception err)
        {
            ErrorMessage.Text = $"An unexpected error occurred: {err.Message}";
        }
        finally
        {
            LoginButton.IsEnabled = true;
            LoginButton.Content = "Login";
        }
    }
}
