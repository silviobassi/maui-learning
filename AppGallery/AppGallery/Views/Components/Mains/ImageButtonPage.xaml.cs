using static Microsoft.Maui.Controls.ImageSource;

namespace AppGallery.Views.Components.Mains;

public partial class ImageButtonPage : ContentPage
{
    bool buttonToggle = false;
    public ImageButtonPage()
    {
        InitializeComponent();
    }

    private void ImageButton_OnClicked(object? sender, EventArgs e)
    {
        buttonToggle = !buttonToggle;

        ImageButton? imageButton = (ImageButton)sender!;

        string poweron = "poweron.png";
        string poweroff = "poweroff.png";

        imageButton!.Source = buttonToggle ? FromFile(poweron) : FromFile(poweroff);
    }
}