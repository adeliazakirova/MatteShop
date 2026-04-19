using System;
using System.Collections.Generic;

namespace MatteShop.Data;

public partial class QualificationRequest
{
    public int Id { get; set; }

    public int MasterId { get; set; }

    public int RequestedLevel { get; set; }

    public string? Status { get; set; }

    public int? ReviewedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Master Master { get; set; } = null!;

    public virtual User? ReviewedByNavigation { get; set; }
}
