namespace AppJogoDaForca.Models;

public class Word(string tips, string text)
{
    public string Tips { get; } = tips;
    public string Text { get; } = text;
}