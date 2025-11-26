using AppGallery.Views.Lists.Models;

namespace AppGallery.Views.Lists;

public partial class PickerListPage : ContentPage
{
    public PickerListPage()
    {
        InitializeComponent();
    }

    private void Button_OnClicked(object? sender, EventArgs e)
    {
        PickerControl.ItemsSource = MovieList.GetMovies();
    }
}