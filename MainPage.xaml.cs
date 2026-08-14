using System.Collections.ObjectModel;

namespace CVZeroWidthBug;

public partial class MainPage : ContentPage
{
    private static readonly Color[] Palette =
    [
        Colors.Red, Colors.Orange, Colors.Gold, Colors.Green, Colors.Blue,
    ];

    public MainPage()
    {
        InitializeComponent();

        Items = new ObservableCollection<CardItem>(
            Enumerable.Range(1, 10).Select(i => new CardItem($"Card {i}", Palette, "dotnet_bot.png")));

        BindingContext = this;
    }

    public ObservableCollection<CardItem> Items { get; }
}

public record CardItem(string Name, IEnumerable<Color> PreviewColors, string ImageSource);
