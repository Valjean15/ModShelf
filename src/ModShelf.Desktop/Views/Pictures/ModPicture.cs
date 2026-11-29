using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace ModShelf.Desktop.Views.Pictures;

/// <summary>
/// A mod's picture, filling its place. One too small to fill it sharp is drawn no larger than it looks sharp at, in the
/// middle, over a blurred copy of itself that fills the place, so it isn't stretched soft. An adult mod's picture,
/// blurred, is drawn blurred across the place as before.
/// </summary>
/// <remarks>
/// The copy is decoded a few pixels wide and scaled up, as a blurred adult picture is, rather than blurred by an effect,
/// so a page of cards costs no more to draw.
/// </remarks>
internal sealed class ModPicture : Panel
{
    public static readonly StyledProperty<string?> FileProperty = AvaloniaProperty.Register<ModPicture, string?>(nameof(File));

    public static readonly StyledProperty<int> DecodeWidthProperty = AvaloniaProperty.Register<ModPicture, int>(nameof(DecodeWidth), 160);

    public static readonly StyledProperty<bool> IsBlurredProperty = AvaloniaProperty.Register<ModPicture, bool>(nameof(IsBlurred));

    private readonly ModImage _backdrop = new()
    {
        IsBlurred = true,
        Stretch = Stretch.UniformToFill,
        IsVisible = false,
        IsHitTestVisible = false,
    };

    private readonly Border _dim = new() { IsVisible = false, IsHitTestVisible = false };

    private readonly ModImage _front = new() { Stretch = Stretch.UniformToFill };

    public ModPicture()
    {
        ClipToBounds = true;
        RenderOptions.SetBitmapInterpolationMode(_backdrop, BitmapInterpolationMode.HighQuality);
        RenderOptions.SetBitmapInterpolationMode(_front, BitmapInterpolationMode.HighQuality);
        _dim.Bind(Border.BackgroundProperty, this.GetResourceObservable("ShelfPictureDimBrush"));
        _front.DecodeWidth = DecodeWidth;
        _front.PropertyChanged += (_, changed) =>
        {
            if (changed.Property == ModImage.NaturalSizeProperty)
            {
                Fit();
            }
        };
        Children.Add(_backdrop);
        Children.Add(_dim);
        Children.Add(_front);
    }

    /// <summary>
    /// The saved picture's file; null for none.
    /// </summary>
    public string? File
    {
        get => GetValue(FileProperty);
        set => SetValue(FileProperty, value);
    }

    /// <summary>
    /// The width to decode it at, in pixels: about twice the width it's shown at, for screens that scale.
    /// </summary>
    public int DecodeWidth
    {
        get => GetValue(DecodeWidthProperty);
        set => SetValue(DecodeWidthProperty, value);
    }

    /// <summary>
    /// Whether it's an adult mod's picture, to be blurred so nothing in it can be made out.
    /// </summary>
    public bool IsBlurred
    {
        get => GetValue(IsBlurredProperty);
        set => SetValue(IsBlurredProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == FileProperty)
        {
            _front.File = File;
            Fit();
        }
        else if (change.Property == DecodeWidthProperty)
        {
            _front.DecodeWidth = DecodeWidth;
        }
        else if (change.Property == IsBlurredProperty)
        {
            _front.IsBlurred = IsBlurred;
            Fit();
        }
        else if (change.Property == BoundsProperty)
        {
            Fit();
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Fit();
    }

    /// <summary>
    /// Takes the place it's given, whatever the picture's size: the picture fits the place, not the other way round.
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        Size wanted = base.MeasureOverride(availableSize);
        return new Size(
            double.IsInfinity(availableSize.Width) ? wanted.Width : availableSize.Width,
            double.IsInfinity(availableSize.Height) ? wanted.Height : availableSize.Height);
    }

    /// <summary>
    /// Draws the picture filling its place, or, when it's too small to fill it sharp, over its blurred copy.
    /// </summary>
    private void Fit()
    {
        double scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
        bool low = !IsBlurred
            && File is not null
            && _front.NaturalSize is { } size
            && size.IsLowFor(Bounds.Width * scaling, Bounds.Height * scaling);
        _backdrop.File = low ? File : null;
        _backdrop.IsVisible = low;
        _dim.IsVisible = low;
        if (low && _front.NaturalSize is { } natural)
        {
            _front.Stretch = Stretch.Uniform;
            _front.MaxWidth = natural.SharpWidth / scaling;
            _front.MaxHeight = natural.SharpHeight / scaling;
            _front.HorizontalAlignment = HorizontalAlignment.Center;
            _front.VerticalAlignment = VerticalAlignment.Center;
        }
        else
        {
            _front.Stretch = Stretch.UniformToFill;
            _front.MaxWidth = double.PositiveInfinity;
            _front.MaxHeight = double.PositiveInfinity;
            _front.HorizontalAlignment = HorizontalAlignment.Stretch;
            _front.VerticalAlignment = VerticalAlignment.Stretch;
        }
    }
}
