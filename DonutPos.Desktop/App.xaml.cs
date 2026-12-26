
using DonutPos.Application.Interfaces;
using DonutPos.Application.Services;
using DonutPos.Desktop.Controls;
using DonutPos.Desktop.Views;
using DonutPos.Infrastructure.Data;
using DonutPos.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;

namespace DonutPos.Desktop
{
    public partial class App : System.Windows.Application
    {
        private ServiceProvider? _serviceProvider;
        private IServiceScope? _appScope;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var services = new ServiceCollection();
            services.AddSingleton(configuration);
            services.AddSingleton<CurrentUserService>();
            services.AddSingleton<CurrentCompanyService>();
            services.AddTransient<ISessionRefreshService, SessionRefreshService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddDbContext<PosDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("PosDatabase")
                ));

            services.AddHttpClient<ICompanyLoginService, CompanyLoginService>();

            services.AddScoped<IUserLoginService, UserLoginService>();

            services.AddScoped<IProductService, ProductService>();

            services.AddScoped<IStartupAuthenticationService, StartupAuthenticationService>();

            services.AddTransient<CompanyLoginWindow>();
            services.AddTransient<UserLoginWindow>();
            services.AddTransient<DashboardWindow>();
            services.AddTransient<DashboardHome>();
            services.AddTransient<InventoryView>();
            services.AddTransient<TopBar>();

            _serviceProvider = services.BuildServiceProvider();

            try
            {
                _appScope = _serviceProvider.CreateScope();

                var startupAuth = _appScope.ServiceProvider
                    .GetRequiredService<IStartupAuthenticationService>();

                bool isCompanyValid =
                    await startupAuth.HasValidCompanyLoginAsync();

                if (isCompanyValid)
                {
                    OpenUserLogin();
                }
                else
                {
                    OpenCompanyLogin();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to start DonutPos.\n\n{ex.Message}",
                    "Startup Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                Shutdown();
            }
        }

        private void OpenCompanyLogin()
        {
            var window = _appScope!.ServiceProvider
                .GetRequiredService<CompanyLoginWindow>();

            MainWindow = window;
            window.Show();
        }

        private void OpenUserLogin()
        {
            var window = _appScope!.ServiceProvider
                .GetRequiredService<UserLoginWindow>();

            MainWindow = window;
            window.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _appScope?.Dispose();
            _serviceProvider?.Dispose();

            base.OnExit(e);
        }
    }
}
