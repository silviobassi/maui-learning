using AppGallery.Views.Lists.Models;
using System.Collections.ObjectModel;
using System.Text;

namespace AppGallery.Views.Lists;

public partial class CollectionViewPage : ContentPage
{
    ObservableCollection<Movie> _movies = [];

    public CollectionViewPage()
    {
        InitializeComponent();
        AddTenMovies();
        BindingContext = MovieList.GetGroupedList();
    }

    private async void RefreshView_OnRefreshing(object? sender, EventArgs e)
    {
        ((sender as RefreshView)!).IsRefreshing = true;

        await Task.Delay(3000);
        BindingContext = MovieList.GetGroupedList();

        ((sender as RefreshView)!).IsRefreshing = false;
    }

    private void ItemsView_OnRemainingItemsThresholdReached(object? sender, EventArgs e)
    {
        AddTenMovies();
    }

    private void AddTenMovies()
    {
        for (int i = 0; i < 20; i++)
        {
            Movie newMovie = new()
            {
                Id = _movies.Count + 1,
                Name = "Movie " + i,
                Description = "Description for movie " + i,
                Duration = TimeSpan.FromMinutes(90 + i * 10),
                LaunchYear = (short)(2000 + i)
            };
            _movies.Add(newMovie);
        }
    }

    private void SelectableItemsView_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        StringBuilder sb = new();

        foreach (Movie movie in e.CurrentSelection)
        {
            sb.Append(movie.Name);
        }

        LblSelectedMovies.Text = sb.ToString();
    }

    private void Button_OnClicked(object? sender, EventArgs e)
    {
        CollectionView collectionView = MoviesListView;
        List<GroupedMovie>? group = (List<GroupedMovie>)collectionView.BindingContext;
        Movie item = group[1][2];
        collectionView.ScrollTo(item, position: ScrollToPosition.Start, animate:true);
    }

    private void MoviesListView_OnScrolled(object? sender, ItemsViewScrolledEventArgs e)
    {
        LblScrollStatus.Text = $"Posicionamento: {e.VerticalOffset} - Espaçamento: {e.VerticalDelta}";
    }
}