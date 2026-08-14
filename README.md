# CollectionView zero-width bug repro (CollectionViewHandler2 / MAUI 10 / iOS)

## Summary

On iOS, with the default `CollectionViewHandler2` introduced as the default `CollectionView`
handler in .NET MAUI 10, some item cells are laid out with what appears to be zero width for a
child element inside the item template - the containing `Border` renders (its outline is visible)
but its content (a row of colored boxes in this repro; a color-preview bar in the real-world app
this was found in) is missing entirely, as if the element were given zero width to lay out its
children into.

This happens **deterministically**: the same items fail on every run, and the same items always
render correctly. It does not require touching the ItemTemplate content itself, `IsVisible`
toggling, or scrolling gestures - items realized outside the CollectionView's very first layout
pass (i.e. anything not fully on-screen the instant the page appears) are the ones affected.

Switching to the legacy (.NET 9) `CollectionViewHandler` on the same `CollectionView` makes the
bug disappear completely, with no other code changes - see `MauiProgram.cs`.

## Repro steps

1. Open this project, run on an iOS simulator or device (net10.0-ios).
2. The page shows 10 cards, each with an image, a row of 5 colored boxes, a title, and a body
   label. Scroll down.
3. Cards that fit inside the very first layout pass before any scrolling show their colored bar
   correctly. Cards realized afterward (via scrolling) show an empty bordered box instead - see
   `bug-repro-default-handler.png` (cards 7, 8, 9 are empty; 6 and 10 are fine).
4. In `MauiProgram.cs`, uncomment the `ConfigureMauiHandlers` block that registers the legacy
   `Microsoft.Maui.Controls.Handlers.Items.CollectionViewHandler` for `CollectionView`, rebuild,
   and repeat - every card now renders correctly, see `fixed-legacy-handler.png`.

## Where the bug lives

`ReproCard.xaml` / `ReproCard.xaml.cs` is a trimmed-down copy of the real-world control this was
found in: a custom `Border`-derived class whose child bindings are wired up in the constructor via
`SetBinding` (not declared in XAML), with a `PreviewColors` bindable property whose
`propertyChanged` callback rebuilds a `Grid`'s `RowDefinitions`/`ColumnDefinitions`/`Children` from
scratch (`previewColorsLayout`). The element that ends up with zero width is
`previewColorsPancakeView`, an inner `Border` with `HorizontalOptions="Fill"`.

Simplifying the item template below this structure (removing the `Image` row above the colored
bar, or using a plain `CollectionView`/DataTemplate without a custom code-behind control) made the
bug stop reproducing, so the combination of these elements seems to matter, not just "a `Fill`
Border inside a `CollectionView` item template" in isolation.

## Environment

- `Microsoft.Maui.Controls` confirmed on this repro: version resolved via `$(MauiVersion)` from
  the installed MAUI workload (10.0.20 at the time of writing). Also independently confirmed still
  reproducing in the separate app this was found in when explicitly pinned to
  `Microsoft.Maui.Controls` 10.0.90 (the latest stable 10.x release as of 2026-08-13).
- iOS Simulator, iPhone 17.
- Related upstream reports with similar symptoms (not confirmed to be the exact same root cause):
  - https://github.com/dotnet/maui/issues/30953
  - https://github.com/dotnet/maui/issues/28541
  - https://github.com/dotnet/maui/issues/21385
  - https://github.com/dotnet/maui/issues/21141
  - https://github.com/dotnet/maui/issues/25650
