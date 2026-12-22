namespace VadiDostum.Controls;

/// <summary>Name, number and bar for one value. Its BindingContext is a Stat.</summary>
public partial class StatBar : ContentView
{
    public StatBar()
    {
        InitializeComponent();
    }

    public Color BarColor
    {
        get => Bar.Color;
        set => Bar.Color = value;
    }
}
