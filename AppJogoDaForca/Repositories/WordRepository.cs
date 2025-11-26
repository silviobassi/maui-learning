using AppJogoDaForca.Models;

namespace AppJogoDaForca.Repositories;

public class WordRepository
{
    public List<Word> Words { get; } =
    [
        new("Animal", "Elefante".ToUpper()),
        new("Fruta", "Banana".ToUpper()),
        new("País", "Brasil".ToUpper()),
        new("Profissão", "Advogado".ToUpper()),
    ];

    public Word GetRandomWord()
    {
        Random random = new();
        var index = random.Next(0, Words.Count);
        return Words[index];
    }
}