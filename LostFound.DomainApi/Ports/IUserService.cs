using LostFound.DomainApi.Models;

namespace LostFound.DomainApi.Ports;

// Port: regjistrimi dhe hyrja e përdoruesve
public interface IUserService
{
    User Register(string fullName, string email, string password);   // regjistro
    User? Login(string email, string password);                      // hyr (null nëse gabim)
    User? GetById(int id);
}