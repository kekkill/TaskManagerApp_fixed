using MahApps.Metro.Controls;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.Windows;
using TaskManagerApp.Data;
using TaskManagerApp.Resources;
using TaskManagerApp.Services;

namespace TaskManagerApp;

public partial class ChooseLanguage : MetroWindow
{
    public string SelectedLanguage { get; private set; } = "ru-RU";

    public ChooseLanguage()
    {
        InitializeComponent();
        LanguageComboBox.SelectedIndex = 0;
    }

    private async void Button_Click(object sender, RoutedEventArgs e)
    {
        try
        {

            string selectedLanguage = LanguageComboBox.SelectedIndex == 0 ? "ru-RU" : "en-US";
            var culture = new CultureInfo(selectedLanguage);
            CultureInfo.CurrentUICulture = culture;
            CultureInfo.CurrentCulture = culture;

            DependencyInjection.Init();

            var contextFactory = DependencyInjection.GetService<IDbContextFactory>();
            using (var context = contextFactory.CreateContext())
            {
                await context.Database.MigrateAsync();  //Поменял на ассинхронный и убрал спиннер
            }

            var authService = DependencyInjection.GetService<AuthService>();
            var loginWindow = new LoginWindow(authService);

            if (loginWindow.ShowDialog() == true && loginWindow.AuthenticatedUser != null)
            {

                DependencyInjection.RegisterAuthenticatedUser(loginWindow.AuthenticatedUser);

                var mainWindow = DependencyInjection.GetService<MainWindow>();

                mainWindow.Show();
                this.Close();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[InitError] {ex.Message}\n{ex.StackTrace}");
            MessageBox.Show(
                $"{Strings.AppInitError}\n{ex.Message}",
                Strings.ErrorMessage,
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
