
using DonutPos.Application.Interfaces;
using DonutPos.Application.Services;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
namespace DonutPos.Desktop;

public partial class CompanyLoginWindow : Window
{
    private readonly ICompanyLoginService _companyLoginService;
    private readonly UserLoginWindow _userLoginWindow;
    private bool isUpdatingPassword = false;
    private readonly CurrentCompanyService _currentCompany;

    public CompanyLoginWindow(ICompanyLoginService companyLoginService, UserLoginWindow userLoginWindow , CurrentCompanyService currentCompany)
    {
        InitializeComponent();
        _companyLoginService = companyLoginService;
        _userLoginWindow = userLoginWindow;
        _currentCompany = currentCompany;



    }



    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            this.DragMove();
        }
    }



    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string username = UsernameTextBox.Text.Trim();
        string business = BusinessTextBox.Text.Trim();
        string password = PasswordInput.Password;

        ErrorMessage.Text = "";

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(business) ||
            string.IsNullOrWhiteSpace(password))
        {
            ErrorMessage.Text = "Please fill in all fields.";
            return;
        }

        try
        {
            LoginButton.IsEnabled = false;
            LoginButton.Content = "Logging in...";

            var result = await _companyLoginService.LoginAsync(
                username,
                business,
                password);

            if (result.Success)
            {
                MessageBox.Show(
                    $"Welcome, {result.BusinessName}!",
                    "Company Login Successful",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _currentCompany.SetCompany(result.BusinessName ?? "Unknown");

                _userLoginWindow.Show();
                Close();
            }
            else
            {
                ErrorMessage.Text = result.ErrorMessage
                    ?? "Company login failed.";
            }
        }
        catch (Exception)
        {
            ErrorMessage.Text = "An unexpected error occurred.";
        }
        finally
        {
            LoginButton.IsEnabled = true;
            LoginButton.Content = "Login";
        }
    }




    // passwor change - hidden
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

    //show passwrod - thilina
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

    //enter key navigation
    private void UsernameTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            BusinessTextBox.Focus();
        }
    }

    private void BusinessTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;

            if (VisiblePasswordInput.Visibility == Visibility.Visible)
                VisiblePasswordInput.Focus();
            else
                PasswordInput.Focus();
        }
    }

    private void PasswordInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            LoginButton.Focus();
            LoginButton.RaiseEvent(
                new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)
            );
        }
    }

    private void VisiblePasswordInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            LoginButton.Focus();
            LoginButton.RaiseEvent(
                new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)
            );
        }
    }



    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        this.Close();
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        this.WindowState = WindowState.Minimized;

    }
}
