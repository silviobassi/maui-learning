namespace AppGallery.Views.Components.Forms;

public partial class SlidePage : ContentPage
{
    public SlidePage()
    {
        InitializeComponent();
    }

    private void SliderName_OnValueChanged(object? sender, ValueChangedEventArgs e)
    {
        if (LblValue != null)
            LblValue.Text = $"Valor antigo: {e.OldValue} - Valor novo: {e.NewValue}";
    }

    private void SliderName_OnDragCompleted(object? sender, EventArgs e)
    {
        LblDRagComplet.Text = "Completou Drag...";
    }

    private void SliderName_OnDragStarted(object? sender, EventArgs e)
    {
        LblDRagInit.Text = "Iniciou Drag...";
    }
}