using AppGallery.Models;
using AppGallery.Repositories;
using AppGallery.Views.Layouts;

namespace AppGallery.Views;

public partial class Menu : ContentPage
{
    public Menu()
    {
        InitializeComponent();

        List<Category> categories = CategoryRepository.GetCategories();

        foreach (Category category in categories)
        {
            Label lblCategory = new Label { Text = category.Name!, FontFamily = "OpenSansSemibold" };

            MenuContainer.Children.Add(lblCategory);

            foreach (Component component in category.Components)
            {
                TapGestureRecognizer tap = new TapGestureRecognizer { CommandParameter = component.Page };
                tap.Tapped += OnTapComponent!;

                Label lblComponentTitle = new Label
                {
                    Text = component.Title!,
                    FontFamily = "OpenSansSemibold",
                    Margin = new Thickness(20, 20, 0, 0),
                    GestureRecognizers = { tap }
                };


                Label lblComponentDescription = new Label
                {
                    Text = component.Description!, Margin = new Thickness(20, 0, 0, 0), GestureRecognizers = { tap }
                };

                MenuContainer.Children.Add(lblComponentTitle);
                MenuContainer.Children.Add(lblComponentDescription);
            }
        }
    }

    private static void OnTapComponent(object sender, EventArgs e)
    {
        Label label = (Label)sender;
        TapGestureRecognizer tap = (TapGestureRecognizer)label.GestureRecognizers.FirstOrDefault()!;
        Type page = (Type)tap.CommandParameter!;

        ((FlyoutPage)Application.Current.MainPage).Detail = new NavigationPage((Page)Activator.CreateInstance(page)!);
        ((FlyoutPage)Application.Current.MainPage).IsPresented = false;
    }

    private void OnTapInicio(object? sender, TappedEventArgs e)
    {
        ((FlyoutPage)App.Current.MainPage).Detail = new NavigationPage(new MainPage());
        ((FlyoutPage)App.Current.MainPage).IsPresented = false;
    }
}