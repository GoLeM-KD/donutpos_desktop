using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class XSupplierMst
{
    public string SupId { get; set; } = null!;

    public string SupName { get; set; } = null!;

    public string? SupAddress { get; set; }

    public string ContactNo { get; set; } = null!;
}
