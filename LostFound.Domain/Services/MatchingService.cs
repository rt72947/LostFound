using LostFound.DomainApi.Models;
using LostFound.DomainApi.Ports;

namespace LostFound.Domain.Services;

// Gjen përputhjet dhe njofton observer-at (Observer pattern)
// Përdor strategjitë për të vendosur nëse dy sende përputhen (Strategy pattern)
public class MatchingService : IItemSubject
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEnumerable<IMatchStrategy> _strategies;
    private readonly List<IItemObserver> _observers = new();

    // Sa strategji duhet të përputhen që dy sende të konsiderohen "match"
    private const int MinScore = 2;

    public MatchingService(IUnitOfWork unitOfWork, IEnumerable<IMatchStrategy> strategies)
    {
        _unitOfWork = unitOfWork;
        _strategies = strategies;
    }

    // ---- Observer pattern ----
    public void Attach(IItemObserver observer) => _observers.Add(observer);

    public void Detach(IItemObserver observer) => _observers.Remove(observer);

    public void Notify(Item lostItem, Item foundItem)
    {
        foreach (var observer in _observers)
            observer.OnMatchFound(lostItem, foundItem);
    }

    // ---- Logjika e përputhjes ----
    // Thirret sa herë shtohet një send i ri
    public void CheckForMatches(Item newItem)
    {
        // nëse sendi i ri është i humbur, kërkojmë mes të gjeturave, dhe anasjelltas
        var oppositeType = newItem.Type == ItemType.Lost ? ItemType.Found : ItemType.Lost;

        var candidates = _unitOfWork.Items
            .Find(i => i.Type == oppositeType && i.Status == ItemStatus.Open);

        foreach (var candidate in candidates)
        {
            var lost = newItem.Type == ItemType.Lost ? newItem : candidate;
            var found = newItem.Type == ItemType.Found ? newItem : candidate;

            // numëro sa strategji thonë "po, përputhen"
            int score = _strategies.Count(s => s.IsMatch(lost, found));

            if (score >= MinScore)
                Notify(lost, found);   // njofto observer-at
        }
    }
}