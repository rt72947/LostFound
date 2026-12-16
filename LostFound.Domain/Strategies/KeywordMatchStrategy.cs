using LostFound.DomainApi.Models;
using LostFound.DomainApi.Ports;

namespace LostFound.Domain.Strategies;

// Strategji 3: përputhet nëse titulli/përshkrimi kanë fjalë të përbashkëta
public class KeywordMatchStrategy : IMatchStrategy
{
    public string Name => "Fjalët kyçe";

    public bool IsMatch(Item lost, Item found)
    {
        var lostWords = GetWords(lost);
        var foundWords = GetWords(found);

        // a ka të paktën një fjalë të përbashkët?
        return lostWords.Intersect(foundWords).Any();
    }

    // Merr fjalët me më shumë se 3 shkronja (injoron "e", "në", "me"...)
    private static HashSet<string> GetWords(Item item)
    {
        var text = $"{item.Title} {item.Description}".ToLower();
        var separators = new[] { ' ', ',', '.', ';', '-', '!', '?' };

        return text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                   .Where(word => word.Length > 3)
                   .ToHashSet();
    }
}