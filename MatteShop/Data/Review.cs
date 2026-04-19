using System;
using System.Collections.Generic;

namespace MatteShop.Data;

public partial class Review
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int? MasterId { get; set; }

    public int? ServiceId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User Client { get; set; } = null!;

    public virtual Master? Master { get; set; }

    public virtual Service? Service { get; set; }
}
