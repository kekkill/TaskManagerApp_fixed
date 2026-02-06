using MahApps.Metro.Controls;
using System.Collections.Generic;
using System.Windows;
using TaskManagerApp.Models;
using TaskManagerApp.Resources;

namespace TaskManagerApp
{
    public partial class InputDialog : MetroWindow
    {
        public string InputText => InputTextBox.Text;
        public int? SelectedWorkerId => WorkersComboBox.SelectedItem is User user ? user.Id : (int?)null;

        public InputDialog(string title, string label, List<User> workers = null)
        {
            InitializeComponent();
            Title = title;
            TitleText.Text = label;

            if (workers != null && workers.Count > 0)
            {
                WorkerPanel.Visibility = Visibility.Visible;
                WorkersComboBox.ItemsSource = workers;
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(InputTextBox.Text))
            {
                MessageBox.Show(Strings.EmptyField, Strings.Warning,
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (WorkerPanel.Visibility == Visibility.Visible && WorkersComboBox.SelectedItem == null)
            {
                MessageBox.Show(Strings.ChooseWorker, Strings.Warning,
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}