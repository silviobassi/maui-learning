namespace Learning.NavigationPage;

public partial class Page1 : ContentPage
{
    public Page1()
    {
        InitializeComponent();
    }

    private void OnNavigationNext(object? sender, EventArgs e)
    {
        Navigation.PushAsync(new Page2());
    }
}