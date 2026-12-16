using LostFound.DomainApi.Models;
using LostFound.DomainApi.Ports;

namespace LostFound.Demo;

// Observer i thjeshtë: shkruan në ekran kur gjendet përputhje
public class ConsoleObserver : IItemObserver
{
    public void OnMatchFound(Item lostItem, Item foundItem)
    {
        Console.WriteLine($"   >>> NJOFTIM: \"{lostItem.Title}\" (i humbur) përputhet me \"{foundItem.Title}\" (i gjetur)!");
    }
}