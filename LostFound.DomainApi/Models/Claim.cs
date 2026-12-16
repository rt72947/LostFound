using System;
using System.Collections.Generic;
using System.Text;

namespace LostFound.DomainApi.Models;

public class Claim
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty; 
    public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

    public int ItemId { get; set; }
    public Item? Item { get; set; }

    public int UserId { get; set; }                     
    public User? User { get; set; }
}
