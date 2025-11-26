using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning.NavigationPage;

public partial class Page2 : ContentPage
{
    public Page2()
    {
        InitializeComponent();
    }

    private void OnNavigationPrev(object? sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    private void OnNavigationNext(object? sender, EventArgs e)
    {
        Navigation.PushAsync(new Page3());
    }
}