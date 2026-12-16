
using DonutPos.Application.Interfaces;
using System.Windows;

namespace DonutPos.Desktop;

public partial class UserLoginWindow : Window
{
    private readonly IUserLoginService _userLoginService;

    public UserLoginWindow(IUserLoginService userLoginService)
    {
        InitializeComponent();
        _userLoginService = userLoginService;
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
                MessageBox.Show(
                    $"Welcome, {result.Username}!",
                    "Login Successful",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

            }
            else
            {
                ErrorMessage.Text = result.ErrorMessage
                    ?? "Login failed.";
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
}
