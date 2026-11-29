using Avalonia.Media.Imaging;

using ModShelf.Presentation.ViewModels.Pictures;

namespace ModShelf.Desktop.Views.Pictures;

/// <summary>
/// Pictures decoded lately, by file and the width asked for, with the size each file's header gives; the least recently
/// used dropped first. Used on the UI thread only.
/// </summary>
/// <remarks>
/// A picture dropped isn't disposed, since an image may still show it; it goes once nothing does.
/// </remarks>
internal sealed class DecodedPictures(int capacity)
{
    private readonly Dictionary<(string File, int Width), LinkedListNode<((string, int) Key, DecodedPicture Picture)>> _byKey = [];
    private readonly LinkedList<((string, int) Key, DecodedPicture Picture)> _byUse = new();

    public bool TryGet((string File, int Width) key, out DecodedPicture? picture)
    {
        if (_byKey.TryGetValue(key, out LinkedListNode<((string, int) Key, DecodedPicture Picture)>? node))
        {
            _byUse.Remove(node);
            _byUse.AddFirst(node);
            picture = node.Value.Picture;
            return true;
        }

        picture = null;
        return false;
    }

    public void Add((string File, int Width) key, DecodedPicture picture)
    {
        if (_byKey.Remove(key, out LinkedListNode<((string, int) Key, DecodedPicture Picture)>? old))
        {
            _byUse.Remove(old);
        }

        _byKey[key] = _byUse.AddFirst((key, picture));
        while (_byKey.Count > capacity && _byUse.Last is { } oldest)
        {
            _byUse.RemoveLast();
            _byKey.Remove(oldest.Value.Key);
        }
    }

    /// <returns>The picture, <paramref name="width"/> pixels wide, or as wide as it is when that's less: it's never made
    /// larger, which would only take more memory. Null when it's gone or isn't a picture.</returns>
    public static DecodedPicture? Decode(string file, int width)
    {
        try
        {
            using FileStream stream = File.OpenRead(file);
            PictureSize? natural = PictureSize.Read(stream);
            int decoded = natural is { } size ? Math.Min(width, size.Width) : width;
            return new DecodedPicture(Bitmap.DecodeToWidth(stream, decoded, BitmapInterpolationMode.HighQuality), natural);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or InvalidOperationException)
        {
            // Cleared meanwhile, or not a picture after all: the image shows nothing, as for no picture.
            return null;
        }
    }
}
