using LostFound.DomainApi.Models;

namespace LostFound.DomainApi.Ports;

// Subject: ai që i njofton observer-at
public interface IItemSubject
{
    void Attach(IItemObserver observer);                    // regjistro observer
    void Detach(IItemObserver observer);                    // hiq observer
    void Notify(Item lostItem, Item foundItem);             // njofto të gjithë
}