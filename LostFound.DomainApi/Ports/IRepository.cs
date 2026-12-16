using System;
using System.Collections.Generic;
using System.Text;

using System.Linq.Expressions;

namespace LostFound.DomainApi.Ports;

// Port i përgjithshëm për qasje te të dhënat (Repository pattern)
// T është çdo entitet: Item, User, Category, Claim
public interface IRepository<T> where T : class
{
    T? GetById(int id);                              // merr një rekord sipas Id
    IEnumerable<T> GetAll();                         // merr të gjitha
    IEnumerable<T> Find(Expression<Func<T, bool>> condition);  // kërko me kusht
    void Add(T entity);                              // shto
    void Update(T entity);                           // ndrysho
    void Remove(T entity);                           // fshi
}