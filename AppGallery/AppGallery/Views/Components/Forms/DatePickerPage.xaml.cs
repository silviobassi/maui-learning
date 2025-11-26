using System.Globalization;

namespace AppGallery.Views.Components.Forms;

public partial class DatePickerPage : ContentPage
{
    public DatePickerPage()
    {
        InitializeComponent();
    }

    private void DatePicker_OnDateSelected(object? sender, DateChangedEventArgs e)
    {
        CultureInfo culture = new("pt-BR");
        LblDate.Text = $"Data antiga: {e.OldDate.ToString("d", culture)}\n" +
                       $"Data nova: {e.NewDate.ToString("d", culture)}";
    }
}