namespace AppGallery.Views.Components.Mains;

public partial class ButtonPage : ContentPage
{
	public ButtonPage()
	{
		InitializeComponent();
	}

    private void Button_OnPressed(object? sender, EventArgs e)
    {
        LblLog.Text += $"\nPressionado: {DateTime.Now}";
    }

    private void Button_OnReleased(object? sender, EventArgs e)
    {
        LblLog.Text += $"\nLiberado: {DateTime.Now}";
    }

    private void Button_OnClicked(object? sender, EventArgs e)
    {
        LblLog.Text += $"\nClicado: {DateTime.Now}";
    }

    private void Button_OnClear(object? sender, EventArgs e)
    {
        LblLog.Text = string.Empty;
    }
}