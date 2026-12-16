using System.Linq.Expressions;
using LostFound.DomainApi.Ports;

namespace LostFound.Demo;

// Repository i rremë: ruan të dhënat në një listë (në vend të databazës)
public class InMemoryRepository<T> : IRepository<T> where T : class
{
    private readonly List<T> _data = new();
    private int _nextId = 1;

    public T? GetById(int id) => _data.FirstOrDefault(e => GetId(e) == id);
    public IEnumerable<T> GetAll() => _data.ToList();
    public IEnumerable<T> Find(Expression<Func<T, bool>> condition)
        => _data.Where(condition.Compile()).ToList();

    public void Add(T entity)
    {
        SetId(entity, _nextId++);   // jep Id automatikisht
        _data.Add(entity);
    }

    public void Update(T entity) { }   // objekti ndryshohet direkt në memorie
    public void Remove(T entity) => _data.Remove(entity);

    private static int GetId(T e) => (int)typeof(T).GetProperty("Id")!.GetValue(e)!;
    private static void SetId(T e, int id) => typeof(T).GetProperty("Id")!.SetValue(e, id);
}