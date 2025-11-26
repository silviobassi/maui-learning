namespace AppJogoDaForca.Services.MainPage;

public class PrinterLetter(IList<int> indexes, string letter, Label label)
{
    public IList<int> Indexes { get; private set; } = indexes;
    public string Letter { get; private set; } = letter;
    public Label Label { get; private set; } = label;

    public void Print()
    {
        foreach (var index in Indexes)
            Label.Text = Label.Text.Remove(index, 1).Insert(index, Letter);
    }
}