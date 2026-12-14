using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class ZRepoSalesOfItem
{
    public string? ItemCode { get; set; }

    public string? ItemName { get; set; }

    public int? Qty { get; set; }

    public decimal? TotalAmount { get; set; }
}
