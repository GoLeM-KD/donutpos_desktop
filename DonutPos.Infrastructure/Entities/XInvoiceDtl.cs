using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class XInvoiceDtl
{
    public string InvId { get; set; } = null!;

    public string ItemId { get; set; } = null!;

    public decimal Qty { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal CostPerUnit { get; set; }
}
