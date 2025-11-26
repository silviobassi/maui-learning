using AppGallery.Views.Lists.Models;

namespace AppGallery.Views.Lists;

public partial class ListViewPage : ContentPage
{
    public ListViewPage()
    {
        InitializeComponent();
        ListViewControl.ItemsSource = MovieList.GetGroupedList().Take(2);
    }

    private void ListViewControl_OnItemSelected(object? sender, SelectedItemChangedEventArgs e)
    {
        Movie? movie = (Movie)e.SelectedItem;
        DisplayAlert("Selected Movie", movie.Name, "Ok");
    }

    private async void ListViewControl_OnRefreshing(object? sender, EventArgs e)
    {
        ListViewControl.IsRefreshing = true;
        await Task.Delay(3000);
        ListViewControl.ItemsSource = MovieList.GetGroupedList();
        ListViewControl.IsRefreshing = false;
    }
}