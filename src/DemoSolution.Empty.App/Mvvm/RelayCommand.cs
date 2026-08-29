using System.Windows.Input;

namespace DemoSolution.Empty.App.Mvvm;

/// <summary>
/// An <see cref="ICommand"/> backed by two delegates, so a view model can
/// expose an action to the view without referencing anything in it.
/// </summary>
public sealed class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    /// <summary>
    /// Delegated to WPF's requery mechanism: the command re-evaluates whenever
    /// the framework decides the UI may have changed, which is enough for a
    /// form this size and keeps the view model free of manual raise calls.
    /// </summary>
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

    public void Execute(object? parameter) => _execute();
}
