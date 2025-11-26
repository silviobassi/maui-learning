namespace AppGallery.Views.Components.Forms;

public partial class StepperPage : ContentPage
{
    public StepperPage()
    {
        InitializeComponent();
    }

    private void Stepper_OnValueChanged(object? sender, ValueChangedEventArgs e)
    {
        LblValue.Text = $"Valor antigo: {e.OldValue} - Valor novo: {e.NewValue}";
    }
}