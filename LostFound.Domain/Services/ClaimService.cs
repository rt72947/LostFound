using LostFound.DomainApi.Models;
using LostFound.DomainApi.Ports;

namespace LostFound.Domain.Services;

public class ClaimService : IClaimService
{
    private readonly IUnitOfWork _unitOfWork;

    public ClaimService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Claim Submit(int itemId, int userId, string message)
    {
        var item = _unitOfWork.Items.GetById(itemId)
                   ?? throw new KeyNotFoundException("Sendi nuk u gjet.");

        if (item.Status != ItemStatus.Open)
            throw new InvalidOperationException("Ky send nuk është më i hapur.");

        if (item.UserId == userId)
            throw new InvalidOperationException("Nuk mund të bësh kërkesë për sendin tënd.");

        var claim = new Claim
        {
            ItemId = itemId,
            UserId = userId,
            Message = message,
            Status = ClaimStatus.Pending
        };

        _unitOfWork.Claims.Add(claim);
        _unitOfWork.SaveChanges();
        return claim;
    }

    public IEnumerable<Claim> GetByItem(int itemId)
        => _unitOfWork.Claims.Find(c => c.ItemId == itemId);

    public void Approve(int claimId)
    {
        var claim = _unitOfWork.Claims.GetById(claimId)
                    ?? throw new KeyNotFoundException("Kërkesa nuk u gjet.");

        claim.Status = ClaimStatus.Approved;
        _unitOfWork.Claims.Update(claim);

        // sendi konsiderohet i kthyer
        var item = _unitOfWork.Items.GetById(claim.ItemId);
        if (item != null)
        {
            item.Status = ItemStatus.Returned;
            _unitOfWork.Items.Update(item);
        }

        // kërkesat e tjera për të njëjtin send refuzohen
        var others = _unitOfWork.Claims
            .Find(c => c.ItemId == claim.ItemId && c.Id != claim.Id
                    && c.Status == ClaimStatus.Pending);

        foreach (var other in others)
        {
            other.Status = ClaimStatus.Rejected;
            _unitOfWork.Claims.Update(other);
        }

        _unitOfWork.SaveChanges();
    }

    public void Reject(int claimId)
    {
        var claim = _unitOfWork.Claims.GetById(claimId)
                    ?? throw new KeyNotFoundException("Kërkesa nuk u gjet.");

        claim.Status = ClaimStatus.Rejected;
        _unitOfWork.Claims.Update(claim);
        _unitOfWork.SaveChanges();
    }
}