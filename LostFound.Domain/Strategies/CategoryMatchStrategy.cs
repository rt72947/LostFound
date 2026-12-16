using LostFound.DomainApi.Models;
using LostFound.DomainApi.Ports;

namespace LostFound.Domain.Strategies;

// Strategji 1: përputhet nëse sendet janë në të njëjtën kategori
public class CategoryMatchStrategy : IMatchStrategy
{
    public string Name => "Kategoria";

    public bool IsMatch(Item lost, Item found)
        => lost.CategoryId == found.CategoryId;
}