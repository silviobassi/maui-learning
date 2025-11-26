namespace Learning.FlyoutPage;

using Microsoft.Maui.Controls;

public partial class Menu : ContentPage
{
    public Menu()
    {
        InitializeComponent();
    }

    private void OnPage1(object? sender, EventArgs e)
    {
        ((FlyoutPage)App.Current.MainPage).Detail = new NavigationPage(new Page1());
    }

    private void OnPage2(object? sender, EventArgs e)
    {
        ((FlyoutPage)App.Current.MainPage).Detail = new NavigationPage(new Page2());
    }

    private void OnPage3(object? sender, EventArgs e)
    {
        ((FlyoutPage)App.Current.MainPage).Detail = new NavigationPage(new Page3());
    }
}