using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

using ModShelf.Presentation.ViewModels.Browse;

namespace ModShelf.Desktop.Views;

public sealed partial class BrowseView : UserControl
{
    public BrowseView()
    {
        InitializeComponent();

        // The focus goes into the filter card as it opens, so its choices and Escape work from the keyboard at once.
        FilterCard.PropertyChanged += (_, change) =>
        {
            if (change.Property == IsVisibleProperty && change.NewValue is true)
            {
                Dispatcher.UIThread.Post(() => FirstFilter.Focus());
            }
        };

        // The mouse's back button goes back from an open mod, as Alt+Left does.
        PointerPressed += (_, pressed) =>
        {
            if (pressed.GetCurrentPoint(this).Properties.PointerUpdateKind == PointerUpdateKind.XButton1Pressed
                && DataContext is BrowseViewModel { BackCommand: { } back }
                && back.CanExecute(null))
            {
                back.Execute(null);
                pressed.Handled = true;
            }
        };
    }
}
