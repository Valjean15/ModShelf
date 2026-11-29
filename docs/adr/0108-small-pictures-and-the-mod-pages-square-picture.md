# 108. Small pictures over a blurred copy, and the mod page's square picture

## Context

Sites give mods' pictures at all sizes: Nexus Mods' thumbnails are a few hundred pixels wide, GameBanana's and mod.io's
are often smaller, and many aren't wide at all. Until 1.1.1 every picture was decoded at the width it was shown at and
drawn to fill its place (`UniformToFill`), so a small one was stretched soft on a card, and very soft across the mod
page, whose banner, 280 pixels high across the whole page, also cropped most of a picture that isn't wide.

For 1.1.1 the human asked for small pictures to be blurred to hide that they're small, and for a square picture on the
mod page instead of the banner.

## Decision

### A picture's size is read from its file, and it's never made larger

`PictureSize.Read` (Presentation) reads a picture's width and height from its file's header (PNG, JPEG, GIF, WebP and
BMP) without decoding it. `DecodedPictures` decodes it at the width asked for, or at its own width when that's less:
decoding it wider only took memory, since it's scaled when it's drawn anyway. The size is kept with the decoded picture,
and `ModImage.NaturalSize` gives it to the view.

### A small picture sits over a blurred copy of itself

A picture is small for its place when filling the place would draw it more than a third larger than it is, in device
pixels (`PictureSize.IsLowFor`, `SharpScale`). `ModPicture`, which cards, thumbnails and the mod page show mods'
pictures with, draws such a picture no larger than that, in the middle, over a copy that fills the place, blurred, and
dimmed a little (`ShelfPictureDimBrush`) so the picture stands out. A picture large enough fills the place as before.

The copy is blurred as adult pictures are: decoded twelve pixels wide and scaled up smoothly. A blur effect would look
a little finer, but it's drawn every frame, for every card of a page of up to 200, while the small decode is done once
and kept with the other decoded pictures.

Adult pictures are unchanged: blurred ones are decoded twelve pixels wide and fill their place, so nothing in them can
be made out; a sharp copy is never drawn for them.

### The mod page's picture is square, beside the name

The banner is gone. The mod page shows one square picture beside the mod's name: 240 pixels with **Cards**, 144 with
**Thumbnails**, and 160 and 96 on a narrow page. It's decoded 480 pixels wide, enough for a screen at twice the scale.
"Adult · blurred" shows on the larger one alone, as the smaller has no room for it. Cards in the Library and Browse stay
sixteen by nine.

## Consequences

- Small pictures look sharp, at the size they are, instead of stretched; large ones look as before.
- Every picture is read twice from disk, its header then its pixels; the header is the first bytes (a JPEG's is after
  its metadata, read up to a megabyte), from a file just opened.
- A file whose header `PictureSize` doesn't know, or can't read, is drawn as before, filling its place.
- Game covers, account pictures and update icons keep `ModImage`: they're drawn small, or are the sites' own banners.

## Testing

`PictureSizeTests` reads each kind of header, a JPEG's past its metadata, and refuses what isn't a picture or is cut
short, leaving the stream where it was; and checks when a picture is small for its place. How they look is checked by
hand: the desktop checklist's 3.5 and 3.8b.
