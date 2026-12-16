using LostFound.DomainApi.Models;
using LostFound.DomainApi.Ports;

namespace LostFound.Domain.Strategies;

// Strategji 2: përputhet nëse vendndodhja është e njëjtë ose e ngjashme
public class LocationMatchStrategy : IMatchStrategy
{
    public string Name => "Vendndodhja";

    public bool IsMatch(Item lost, Item found)
    {
        var a = lost.Location.Trim().ToLower();
        var b = found.Location.Trim().ToLower();

        if (a == "" || b == "") return false;

        // p.sh. "qendra" dhe "qendra e prishtinës" konsiderohen të përputhura
        return a.Contains(b) || b.Contains(a);
    }
}