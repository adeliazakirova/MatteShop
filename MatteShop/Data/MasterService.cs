using System;
using System.Collections.Generic;

namespace MatteShop.Data;

public partial class MasterService
{
    public int MasterId { get; set; }

    public int ServiceId { get; set; }

    public DateTime? AssignedAt { get; set; }

    public virtual Master Master { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;
}
