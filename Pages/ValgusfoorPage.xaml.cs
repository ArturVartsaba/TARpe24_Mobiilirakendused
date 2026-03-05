using Microsoft.Maui.Controls.Shapes;

namespace TARpe24_Mobiilirakendused;

public partial class ValgusfoorPage : ContentPage
{
    // Muutujad
    bool _valgusfoorOn = false;

    // Layouts
    VerticalStackLayout vst;
    HorizontalStackLayout hst;

    // Tekst
    Label message;

    // Valgused (kujundid)
    Ellipse roheline;
    Ellipse kollane;
    Ellipse punane;

    public ValgusfoorPage()
    {
        // Nuppud
        hst = new HorizontalStackLayout
        {
            Padding = 20,
            Spacing = 40,
            HorizontalOptions = LayoutOptions.Center
        };

        Button sisseNupp = new Button
        {
            Text = "sisse",
            FontSize = 22,
            TextColor = Colors.Black,
            BackgroundColor = Colors.LightGray,
            CornerRadius = 10,
            HeightRequest = 40,
        };

        Button väljaNupp = new Button
        {
            Text = "välja",
            FontSize = 22,
            TextColor = Colors.Black,
            BackgroundColor = Colors.LightGray,
            CornerRadius = 10,
            HeightRequest = 40,
        };

        hst.Add(sisseNupp);
        hst.Add(väljaNupp);

        // Tegevused
        sisseNupp.Clicked += Activate;
        väljaNupp.Clicked += Deactivate;

        // Valgusfoor
        message = new Label
        {
            Text = "Lülita esmalt foor sisse",
            FontSize = 24,
            TextColor = Colors.Black,
            HorizontalOptions = LayoutOptions.Center
        };

        punane = new Ellipse
        {
            WidthRequest = 125,
            HeightRequest = 125,
            Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145)),
            HorizontalOptions = LayoutOptions.Center
        };
        TapGestureRecognizer tapPunane = new TapGestureRecognizer();
        punane.GestureRecognizers.Add(tapPunane);
        tapPunane.Tapped += (sender, e) => SelectColor(0);

        kollane = new Ellipse
        {
            WidthRequest = 125,
            HeightRequest = 125,
            Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145)),
            HorizontalOptions = LayoutOptions.Center
        };
        TapGestureRecognizer tapKollane = new TapGestureRecognizer();
        kollane.GestureRecognizers.Add(tapKollane);
        tapKollane.Tapped += (sender, e) => SelectColor(1);

        roheline = new Ellipse
        {
            WidthRequest = 125,
            HeightRequest = 125,
            Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145)),
            HorizontalOptions = LayoutOptions.Center
        };
        TapGestureRecognizer tapRoheline = new TapGestureRecognizer();
        roheline.GestureRecognizers.Add(tapRoheline);
        tapRoheline.Tapped += (sender, e) => SelectColor(2);

        vst = new VerticalStackLayout
        {
            Padding = 20,
            Spacing = 15,
            Children = { message, punane, kollane, roheline, hst },
            HorizontalOptions = LayoutOptions.Center
        };
        Content = vst;
    }

    // Käivita valgusfoor
    private void Activate(object? sender, EventArgs e)
    {
        if (_valgusfoorOn == false)
        {
            punane.Fill = new SolidColorBrush(Color.FromRgb(256, 0, 0));
            kollane.Fill = new SolidColorBrush(Color.FromRgb(256, 256, 0));
            roheline.Fill = new SolidColorBrush(Color.FromRgb(0, 256, 0));

            message.Text = "Vali valgus";

            _valgusfoorOn = true;
        }
    }

    // Lülita valgusfoor välja
    private void Deactivate(object? sender, EventArgs e)
    {
        if (_valgusfoorOn == true)
        {
            punane.Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145));
            kollane.Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145));
            roheline.Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145));

            message.Text = "Lülita esmalt foor sisse";

            _valgusfoorOn = false;
        }
    }

    // Värvi valimine
    private void SelectColor(int selected)
    {
        if (_valgusfoorOn == true)
        {
            switch (selected)
            {
                case 0:

                    punane.Fill = new SolidColorBrush(Color.FromRgb(256, 0, 0));
                    kollane.Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145));
                    roheline.Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145));

                    message.Text = "Seisa";

                    break;
                case 1:

                    punane.Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145));
                    kollane.Fill = new SolidColorBrush(Color.FromRgb(256, 256, 0));
                    roheline.Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145));

                    message.Text = "Valmista";

                    break;
                case 2:

                    punane.Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145));
                    kollane.Fill = new SolidColorBrush(Color.FromRgb(145, 145, 145));
                    roheline.Fill = new SolidColorBrush(Color.FromRgb(0, 256, 0));

                    message.Text = "Sõida";

                    break;
                default:

                    break;
            }
        }
    }
}