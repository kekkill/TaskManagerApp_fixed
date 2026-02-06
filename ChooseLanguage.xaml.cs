using MahApps.Metro.Controls;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using TaskManagerApp.Data;
using TaskManagerApp.Repositories;
using TaskManagerApp.Resources;
using TaskManagerApp.Services;
using TaskManagerApp.ViewModels;

namespace TaskManagerApp
{
    public partial class ChooseLanguage : MetroWindow
    {
        public string SelectedLanguage { get; private set; } = "ru-RU";

        public ChooseLanguage()
        {
            InitializeComponent();
            LanguageComboBox.SelectedIndex = 0;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string selectedLanguage = LanguageComboBox.SelectedIndex == 0 ? "ru-RU" : "en-US";
                var culture = new CultureInfo(selectedLanguage);
                CultureInfo.CurrentUICulture = culture;
                CultureInfo.CurrentCulture = culture;

                var contextFactory = new DbContextFactory(AppSettings.ConnectionString);

                using (var context = contextFactory.CreateContext())
                {
                    context.Database.Migrate(); 
                }

                var authService = new AuthService(contextFactory);
                var loginWindow = new LoginWindow(authService);
                bool isLoggedIn = loginWindow.ShowDialog() == true;

                if (isLoggedIn && loginWindow.AuthenticatedUser != null)
                {
                    var taskRepo = new EfTaskRepository(contextFactory);
                    var processRepo = new EfProcessRepository(contextFactory);
                    var taskService = new TaskService(taskRepo, loginWindow.AuthenticatedUser);
                    var processService = new ProcessService(processRepo, loginWindow.AuthenticatedUser);

                    var dialogService = new DialogService();
                    var viewModel = new MainViewModel(
                        taskService,
                        processService,
                        loginWindow.AuthenticatedUser,
                        dialogService
                    );

                    var mainWindow = new MainWindow(viewModel);
                    mainWindow.Show();
                    Close();
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(Strings.InitError + $" {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show(
                    Strings.AppInitError + $"\n{ex.Message}",
                    Strings.ErrorMessage,
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }
    }
}