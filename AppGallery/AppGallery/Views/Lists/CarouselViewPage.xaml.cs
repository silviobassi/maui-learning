using AppGallery.Views.Lists.Models;

namespace AppGallery.Views.Lists;

public partial class CarouselViewPage : ContentPage
{
	public CarouselViewPage()
	{
		InitializeComponent();
        CarouselViewControl.ItemsSource = MovieList.GetMovies();
    }
}