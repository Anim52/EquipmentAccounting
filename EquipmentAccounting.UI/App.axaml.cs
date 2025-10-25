using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using EquipmentAccounting.App.Services;
using EquipmentAccounting.App.ViewModels;
using EquipmentAccounting.Core.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Globalization;

namespace EquipmentAccounting.UI
{
    public partial class App : Application
    {
        public static ServiceProvider? _serviceProvider;

        public override void Initialize() => AvaloniaXamlLoader.Load(this);

        public static T Resolve<T>() where T : notnull
        {
            if (_serviceProvider == null)
                throw new InvalidOperationException("ServiceProvider not initialized");
            return _serviceProvider.GetRequiredService<T>();
        }

        public override void OnFrameworkInitializationCompleted()
        {
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("ru-RU");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("ru-RU");
        
                    var _ctx = new AppDbContext();
            SeedData.Initialize(_ctx);

            var services = new ServiceCollection();

            // Контекст базы данных
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EquipmentAccountingDb;Trusted_Connection=True;MultipleActiveResultSets=true"));

        // Сервисы
        
            services.AddScoped<AuthService>();
            services.AddScoped<UserService>();
            services.AddScoped<EquipmentService>();
            services.AddScoped<CategoryService>();
            services.AddScoped<LocationService>();
            services.AddScoped<ResponsiblePersonService>();

            // ViewModels
            services.AddTransient<LoginViewModel>();
            services.AddTransient<RegisterViewModel>();
            services.AddTransient<MainViewModel>();

            services.AddTransient<UserViewModel>();
            services.AddTransient<EquipmentViewModel>();
            services.AddTransient<CategoryViewModel>();
            services.AddTransient<LocationViewModel>();
            services.AddTransient<ResponsiblePersonViewModel>();

            // Если используешь ViewModel'и редактирования
            services.AddTransient<EquipmentEditViewModel>();
            services.AddTransient<CategoryEditViewModel>();


            _serviceProvider = services.BuildServiceProvider();

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var loginVm = Resolve<LoginViewModel>();
                var loginWindow = new LoginView { DataContext = loginVm };

                // Успешный вход
                loginVm.LoginSucceeded += user =>
                {
                    var mainVm = new MainViewModel(
                        Resolve<EquipmentViewModel>(),
                        Resolve<CategoryViewModel>(),
                        Resolve<LocationViewModel>(),
                        Resolve<ResponsiblePersonViewModel>(),
                        Resolve<UserViewModel>());

                    var mainWindow = new MainWindow { DataContext = mainVm };
                    mainWindow.Show();
                    // Выход
                    mainVm.LogoutRequested += () =>
                    {
                        desktop.MainWindow = loginWindow;
                        loginWindow.DataContext = Resolve<LoginViewModel>();
                        mainWindow.Close();
                    };

                    desktop.MainWindow = mainWindow;
                    loginWindow.Close();
                };

                desktop.MainWindow = loginWindow; // Avalonia сама покажет окно
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}