using System;
using System.Collections.Generic;

namespace MatteShop.Data;

public partial class Collection
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
