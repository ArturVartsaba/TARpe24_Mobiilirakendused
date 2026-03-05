using Microsoft.Maui.Controls.Shapes;

namespace TARpe24_Mobiilirakendused.Pages;

public partial class LumememmPage : ContentPage
{
    Picker valikTegevus;
    Button tegevus;
    Label tegevusInfo;

    // Paigutus
    AbsoluteLayout layout1;

    // Kujundid
    BoxView box;
    Ellipse pall1;
    Ellipse pall2;
    Ellipse pall3;
    public LumememmPage()
    {
        pall1 = new Ellipse
        {
            WidthRequest = 125,
            HeightRequest = 125,
            Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145)),
            HorizontalOptions = LayoutOptions.Center
        };
        layout1 = new AbsoluteLayout
        {
            Padding = 20
        };
        Content = layout1;
    }
}