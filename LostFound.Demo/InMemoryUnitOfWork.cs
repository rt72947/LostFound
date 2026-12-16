using LostFound.DomainApi.Models;
using LostFound.DomainApi.Ports;

namespace LostFound.Demo;

public class InMemoryUnitOfWork : IUnitOfWork
{
    public IRepository<Item> Items { get; } = new InMemoryRepository<Item>();
    public IRepository<User> Users { get; } = new InMemoryRepository<User>();
    public IRepository<Category> Categories { get; } = new InMemoryRepository<Category>();
    public IRepository<Claim> Claims { get; } = new InMemoryRepository<Claim>();

    public int SaveChanges() => 0;   // s'ka çfarë të ruajë, gjithçka është në memorie
}