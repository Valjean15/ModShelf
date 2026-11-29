using Avalonia.Media.Imaging;

using ModShelf.Presentation.ViewModels.Pictures;

namespace ModShelf.Desktop.Views.Pictures;

/// <summary>
/// A picture decoded to be shown, and its size in pixels as its file says: null when the file doesn't say.
/// </summary>
internal sealed record DecodedPicture(Bitmap Bitmap, PictureSize? Natural);
