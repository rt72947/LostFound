using LostFound.DomainApi.Models;
using LostFound.DomainApi.Ports;

namespace LostFound.Domain.Services;

public class ItemService : IItemService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly MatchingService _matchingService;

    public ItemService(IUnitOfWork unitOfWork, MatchingService matchingService)
    {
        _unitOfWork = unitOfWork;
        _matchingService = matchingService;
    }

    public Item Report(Item item)
    {
        // validimi bazë
        if (string.IsNullOrWhiteSpace(item.Title))
            throw new ArgumentException("Titulli është i detyrueshëm.");

        item.Status = ItemStatus.Open;
        if (item.Date == default) item.Date = DateTime.Now;

        _unitOfWork.Items.Add(item);
        _unitOfWork.SaveChanges();            // së pari ruaje, që të ketë Id

        // pastaj kontrollo për përputhje (Strategy + Observer)
        _matchingService.CheckForMatches(item);

        return item;
    }

    public Item? GetById(int id) => _unitOfWork.Items.GetById(id);

    public IEnumerable<Item> GetAll() => _unitOfWork.Items.GetAll();

    public IEnumerable<Item> Search(string? text, int? categoryId, ItemType? type)
    {
        var query = _unitOfWork.Items.GetAll()
                               .Where(i => i.Status == ItemStatus.Open);

        if (!string.IsNullOrWhiteSpace(text))
        {
            var t = text.ToLower();
            query = query.Where(i => i.Title.ToLower().Contains(t)
                                  || i.Description.ToLower().Contains(t));
        }

        if (categoryId.HasValue)
            query = query.Where(i => i.CategoryId == categoryId.Value);

        if (type.HasValue)
            query = query.Where(i => i.Type == type.Value);

        return query.ToList();
    }

    public void MarkAsReturned(int itemId)
    {
        var item = _unitOfWork.Items.GetById(itemId)
                   ?? throw new KeyNotFoundException("Sendi nuk u gjet.");

        item.Status = ItemStatus.Returned;
        _unitOfWork.Items.Update(item);
        _unitOfWork.SaveChanges();
    }

    public IEnumerable<Item> GetByUser(int userId)
    => _unitOfWork.Items.Find(i => i.UserId == userId);
}