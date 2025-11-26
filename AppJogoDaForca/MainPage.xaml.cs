using System.Diagnostics.CodeAnalysis;
using AppJogoDaForca.Extensions;
using AppJogoDaForca.Models;
using AppJogoDaForca.Repositories;
using AppJogoDaForca.Services.MainPage;

namespace AppJogoDaForca;

[SuppressMessage("ReSharper", "AccessToStaticMemberViaDerivedType")]
public partial class MainPage : ContentPage
{
    private Word _word;
    private int _errors;
    private PrinterLetter _printerLetter;
    private IList<int> Indexes { get; set; } = [];
    private string _letter = string.Empty;

    public MainPage()
    {
        InitializeComponent();
        ResetScreen();
    }

    private async void OnButtonClicked(object sender, EventArgs e)
    {
        try
        {
            var button = (Button)sender;
            button.IsEnabled = false;

            _letter = button.Text;
            Indexes = _word.Text.IndexesFor(_letter);

            if (await MissedMove(button)) return;

            _printerLetter = new PrinterLetter(Indexes, _letter, LblText);
            _printerLetter.Print();

            button.Style = MarkSelectedLetters("Success") ?? button.Style;

            await GameCompleted(button);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
        }
    }

    private async Task GameCompleted(Button button)
    {
        await YouWin();
    }

    private async Task<bool> MissedMove(Button button)
    {
        if (Indexes.Count == 0)
        {
            _errors++;

            HandlesComponentsWhenThePlayerMisses(button);

            await IsGameOver();

            return true;
        }

        return false;
    }

    private void HandlesComponentsWhenThePlayerMisses(Button button)
    {
        Forca.Source = ImageSource.FromFile($"forca{_errors + 1}.png");
        button.Style = MarkSelectedLetters("Fail") ?? button.Style;
    }

    private static Style? MarkSelectedLetters(string typeOfMarking)
    {
        return App.Current!.Resources.MergedDictionaries.ElementAt(1)[typeOfMarking] as Style;
    }

    private async Task IsGameOver()
    {
        if (_errors == 6)
        {
            await DisplayAlert("Perdeu!", "Você foi enforcado!", "Novo Jogo");
            ResetScreen();
        }
    }

    private async Task YouWin()
    {
        if (LblText.Text.Equals(_word.Text))
        {
            await DisplayAlert("Parabéns!", "Você ganhou!", "Novo Jogo");
            ResetScreen();
        }
    }


    private void ResetScreen()
    {
        _errors = 0;
        Forca.Source = ImageSource.FromFile("forca1.png");
        ResetVirtualKeyboard();

        var wordRepository = new WordRepository();
        _word = wordRepository.GetRandomWord();

        LblTips.Text = _word.Tips;
        LblText.Text = new string('_', _word.Text.Length);
    }

    private void ResetVirtualKeyboard()
    {
        foreach (var view in KeyboardContainer.Children)
        {
            var keyboardContainerChild = (HorizontalStackLayout)view;
            ResetButtons(keyboardContainerChild);
        }
    }

    private static void ResetButtons(HorizontalStackLayout stackLayout)
    {
        foreach (var view in stackLayout)
        {
            var button = (Button)view;
            button.IsEnabled = true;
            button.Style = null!;
        }
    }

    private void OnClickedReset(object? sender, EventArgs e)
    {
        ResetScreen();
    }
}