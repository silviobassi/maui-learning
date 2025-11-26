namespace AppJogoDaForca.Extensions;

public static class StringExtensions
{
    public static List<int> IndexesFor(this string str, string value)
    {
        if (string.IsNullOrEmpty(value))
            throw new ArgumentException("the string to find may not be empty", nameof(value));

        List<int> indexes = [];
        for (var index = 0;; index += value.Length)
        {
            index = str.IndexOf(value, index, StringComparison.Ordinal);
            if (index == -1) break;

            indexes.Add(index);
        }

        return indexes;
    }
}