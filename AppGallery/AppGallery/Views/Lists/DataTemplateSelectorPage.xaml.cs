using AppGallery.Views.Lists.Models;

namespace AppGallery.Views.Lists;

public partial class DataTemplateSelectorPage : ContentPage
{
	public DataTemplateSelectorPage()
	{
		InitializeComponent();
        CollectionViewControl.ItemsSource = MovieList.GetMovies();
    }
}