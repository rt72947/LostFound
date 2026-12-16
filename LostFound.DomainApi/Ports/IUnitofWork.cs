using LostFound.DomainApi.Models;

namespace LostFound.DomainApi.Ports;

// Unit of Work: grupon repository-t dhe i ruan të gjitha ndryshimet njëherësh
public interface IUnitOfWork
{
    IRepository<Item> Items { get; }
    IRepository<User> Users { get; }
    IRepository<Category> Categories { get; }
    IRepository<Claim> Claims { get; }

    int SaveChanges();   // ruan ndryshimet në databazë
}