using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.ViewModels;
using PhoneBook.Services;
using PhoneBook.Models;

namespace PhoneBook
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // ================================================================
            // СОЗДАНИЕ БАЗЫ ДАННЫХ (если её нет)
            // ================================================================
            DatabaseInitializer.InitializeDatabase();

            // ================================================================
            // НАСТРОЙКА DI
            // ================================================================
            var services = new ServiceCollection();

            // Регистрация DbContext
            services.AddDbContext<PhoneBookContext>(options =>
                options.UseSqlite(DatabaseInitializer.GetConnectionString()),
                ServiceLifetime.Scoped);

            // Сервисы
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<INavigationService, NavigationService>();

            // ViewModels
            services.AddTransient<ContactsListViewModel>();
            services.AddTransient<AboutViewModel>();
            services.AddTransient<ContactEditViewModel>();
            services.AddSingleton<MainWindowViewModel>();

            // Главное окно
            services.AddSingleton<MainWindow>(sp =>
            {
                var window = new MainWindow();
                window.DataContext = sp.GetRequiredService<MainWindowViewModel>();
                return window;
            });

            var serviceProvider = services.BuildServiceProvider();
            var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}