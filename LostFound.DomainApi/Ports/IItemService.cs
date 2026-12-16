using LostFound.DomainApi.Models;

namespace LostFound.DomainApi.Ports;

// Port: çfarë mund të bëhet me sendet (e përdor RestAdapter)
public interface IItemService
{
    Item Report(Item item);                                   // raporto send të humbur/gjetur
    Item? GetById(int id);
    IEnumerable<Item> GetAll();
    IEnumerable<Item> Search(string? text, int? categoryId, ItemType? type);
    IEnumerable<Item> GetByUser(int userId);                  // sendet e një përdoruesi
    void MarkAsReturned(int itemId);                          // sendi u kthye te pronari
}