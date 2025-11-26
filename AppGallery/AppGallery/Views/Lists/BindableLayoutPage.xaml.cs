using AppGallery.Views.Lists.Models;

namespace AppGallery.Views.Lists;

public partial class BindableLayoutPage : ContentPage
{
    public BindableLayoutPage()
    {
        InitializeComponent();
        BindableLayout
            .SetItemsSource(VerticalStackLayoutControl, MovieList.GetMovies());
    }
}