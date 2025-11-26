namespace AppGallery.Views.Components.Forms;

public partial class SearchbarPage : ContentPage
{
    public SearchbarPage()
    {
        InitializeComponent();
    }

    private void SearchBar_OnSearchButtonPressed(object? sender, EventArgs e)
    {
        if (sender is not null)
            LblSearch.Text = $"Valor pesquisado: {((SearchBar)sender).Text}";
    }
}