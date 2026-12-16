using LostFound.DomainApi.Models;

namespace LostFound.DomainApi.Ports;

// Observer: ai që "dëgjon" kur gjendet një përputhje
public interface IItemObserver
{
    void OnMatchFound(Item lostItem, Item foundItem);
}