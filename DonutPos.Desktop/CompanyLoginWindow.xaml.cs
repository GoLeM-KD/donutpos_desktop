
using DonutPos.Application.Interfaces;
using System.Windows;
using System.Windows;
using System.Windows.Input;
namespace DonutPos.Desktop;

public partial class CompanyLoginWindow : Window
{
    private readonly ICompanyLoginService _companyLoginService;
    private readonly UserLoginWindow _userLoginWindow;
    public CompanyLoginWindow(ICompanyLoginService companyLoginService, UserLoginWindow userLoginWindow)
    {
        InitializeComponent();
        _companyLoginService = companyLoginService;
        _userLoginWindow = userLoginWindow;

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

   

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        this.Close();
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        this.WindowState = WindowState.Minimized;

    }
}
