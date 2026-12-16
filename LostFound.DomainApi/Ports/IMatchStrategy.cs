using LostFound.DomainApi.Models;

namespace LostFound.DomainApi.Ports;

// Strategy: çdo algoritëm përputhjeje e zbaton këtë ndërfaqe
public interface IMatchStrategy
{
    string Name { get; }                           // emri i strategjisë
    bool IsMatch(Item lost, Item found);           // a përputhet i humburi me të gjeturin?
}