namespace AppGallery.Views.Components.Forms;

public partial class PickerPage : ContentPage
{
    public PickerPage()
    {
        InitializeComponent();
    }

    private void Picker_OnSelectedIndexChanged(object? sender, EventArgs e)
    {
        if (sender is null) return;

        Picker itemType = (Picker)sender;

        object selectedItem = itemType.SelectedItem;
        int selectedIndex = itemType.SelectedIndex;

        LblValue.Text = $"Foi selecionado: [{selectedIndex}, {selectedItem}]";
    }
}