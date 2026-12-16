using System;
using System.Collections.Generic;
using System.Text;

namespace LostFound.DomainApi.Models;

public class Item
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;  
    public DateTime Date { get; set; }  

    public ItemType Type { get; set; } 
    public ItemStatus Status { get; set; } = ItemStatus.Open;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int UserId { get; set; }                  
    public User? User { get; set; }
}
