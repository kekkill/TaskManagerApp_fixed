using System.Collections.Generic;
using System.Windows;
using TaskManagerApp.Models;

namespace TaskManagerApp.Services
{
    public class DialogService : IDialogService
    {
        public bool ShowInputDialog(string title, string label, List<User> workers, out string inputText, out int? selectedWorkerId)
        {
            inputText = null;
            selectedWorkerId = null;

            var dialog = new InputDialog(title, label, workers);
            if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.InputText))
            {
                inputText = dialog.InputText;
                selectedWorkerId = dialog.SelectedWorkerId;
                return true;
            }
            return false;
        }

        public MessageBoxResult ShowMessageBox(string message, string caption, MessageBoxButton buttons, MessageBoxImage icon)
        {
            return MessageBox.Show(message, caption, buttons, icon);
        }
    }
}