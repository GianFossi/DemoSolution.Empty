using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DemoSolution.Empty.App.Mvvm;

/// <summary>
/// Minimal <see cref="INotifyPropertyChanged"/> base class for the view models.
/// The shell deliberately carries its own two-file MVVM layer instead of a
/// framework: the point of the sample is the boundary between the F# domain and
/// the C# user interface, and a toolkit would only hide it.
/// </summary>
public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Raises a change notification for one property.</summary>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /// <summary>
    /// Assigns a backing field and notifies only when the value really changed.
    /// Returns whether the assignment happened, so callers can chain follow-up
    /// work such as invalidating a stale result.
    /// </summary>
    protected bool SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
