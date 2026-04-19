using System;
using System.Collections.Generic;

namespace MatteShop.Data;

public partial class ServiceHistory
{
    public int Id { get; set; }

    public int ServiceId { get; set; }

    public int ChangedBy { get; set; }

    public string? OldName { get; set; }

    public string? OldDescription { get; set; }

    public decimal? OldPrice { get; set; }

    public int? OldDurationMinutes { get; set; }

    public string? NewName { get; set; }

    public string? NewDescription { get; set; }

    public decimal? NewPrice { get; set; }

    public int? NewDurationMinutes { get; set; }

    public DateTime? ChangedAt { get; set; }

    public virtual User ChangedByNavigation { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;
}
