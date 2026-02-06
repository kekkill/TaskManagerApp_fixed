using System.Collections.Generic;
using System.Windows;
using TaskManagerApp.Models;

namespace TaskManagerApp.Services
{
    public interface IDialogService
    {
        bool ShowInputDialog(string title, string label, List<User> workers, out string inputText, out int? selectedWorkerId);
        MessageBoxResult ShowMessageBox(string message, string caption, MessageBoxButton buttons, MessageBoxImage icon);
    }
}