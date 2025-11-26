using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGallery.Views.Components.Forms;

public partial class CheckBoxPage : ContentPage
{
    public CheckBoxPage()
    {
        InitializeComponent();
    }

    private void CheckBox_OnCheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (e.Value)
        {
            CheckBox checkBox = (CheckBox)sender!;
            HorizontalStackLayout stack = (HorizontalStackLayout)checkBox.Parent;
            Label label = (Label)stack.Children[1];

            LblLanguage.Text = label.Text;
        }
   
    }
}