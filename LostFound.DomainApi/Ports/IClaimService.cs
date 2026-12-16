using LostFound.DomainApi.Models;

namespace LostFound.DomainApi.Ports;

// Port: kërkesat për pronësi
public interface IClaimService
{
    Claim Submit(int itemId, int userId, string message);     // dërgo kërkesë
    IEnumerable<Claim> GetByItem(int itemId);
    void Approve(int claimId);                                // miratim
    void Reject(int claimId);                                 // refuzim
}