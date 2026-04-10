using System;
using System.Windows.Input;

namespace TodoApp.Commands
{
    // Command used when the action needs a value, like the task to delete.
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool>? _canExecute;

        public RelayCommand(Action<T> execute, Func<T, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            // Stop here if WPF did not give us a value for a required value type.
            if (parameter == null && typeof(T).IsValueType)
                return false;

            return _canExecute == null || _canExecute((T)parameter!);
        }

        public void Execute(object? parameter)
        {
            // Use the same safety check here before trying to use the value.
            if (parameter == null && typeof(T).IsValueType)
                return;

            _execute((T)parameter!);
        }

        public event EventHandler? CanExecuteChanged;

        public void RaiseCanExecuteChanged()
        {
            // Ask WPF to refresh the enabled state of the control.
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
