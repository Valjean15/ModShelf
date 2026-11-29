using Avalonia.Controls;
using Avalonia.Input;

using ModShelf.Presentation.ViewModels.Library;

namespace ModShelf.Desktop.Views;

public sealed partial class LibraryView : UserControl
{
    public LibraryView()
    {
        InitializeComponent();

        // The mouse's back button goes back from an open mod, as Alt+Left does.
        PointerPressed += (_, pressed) =>
        {
            if (pressed.GetCurrentPoint(this).Properties.PointerUpdateKind == PointerUpdateKind.XButton1Pressed
                && DataContext is LibraryViewModel { BackCommand: { } back }
                && back.CanExecute(null))
            {
                back.Execute(null);
                pressed.Handled = true;
            }
        };
    }
}
