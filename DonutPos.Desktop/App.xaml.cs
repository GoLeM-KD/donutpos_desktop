using DonutPos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using DonutPos.Application.Interfaces;
using DonutPos.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using DonutPos.Application.Interfaces;
using DonutPos.Infrastructure.Services;

namespace DonutPos.Desktop
{
    public partial class App : System.Windows.Application
    {
        private ServiceProvider? _serviceProvider;

        protected override async  void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var services = new ServiceCollection();

            services.AddHttpClient<ICompanyLoginService, CompanyLoginService>();

            services.AddScoped<IUserLoginService, UserLoginService>();
            
        

            services.AddSingleton(configuration);

            services.AddDbContext<PosDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("PosDatabase")
                ));

            services.AddTransient<CompanyLoginWindow>();
            services.AddTransient<UserLoginWindow>();
            services.AddTransient<MainWindow>();

            _serviceProvider = services.BuildServiceProvider();




            var companyLoginWindow =
            _serviceProvider.GetRequiredService<CompanyLoginWindow>();

            companyLoginWindow.Show();

        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}