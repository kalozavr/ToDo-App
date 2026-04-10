using System;
using System.Windows.Input;

namespace TodoApp.Commands
{
    // Simple command for buttons that do not pass any extra data.
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            // If no condition was provided, the command can run.
            return _canExecute == null || _canExecute();
        }

        public void Execute(object? parameter)
        {
            // Run the method connected to this command.
            _execute();
        }

        public event EventHandler? CanExecuteChanged;

        public void RaiseCanExecuteChanged()
        {
            // Ask WPF to refresh the enabled state of the button.
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
