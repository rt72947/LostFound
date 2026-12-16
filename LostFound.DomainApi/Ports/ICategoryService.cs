using LostFound.DomainApi.Models;

namespace LostFound.DomainApi.Ports;

// Port: leximi i kategorive
public interface ICategoryService
{
    IEnumerable<Category> GetAll();
    Category? GetById(int id);
}