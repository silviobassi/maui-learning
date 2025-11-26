namespace AppGallery.Views.Components.Forms;

public partial class SwitchPage : ContentPage
{
	public SwitchPage()
	{
		InitializeComponent();
	}

    private void Switch_OnToggled(object? sender, ToggledEventArgs e)
    {
        LblSwitch.Text = e.Value ? $"Você ligou!" : "Você desligou!";
    }
}