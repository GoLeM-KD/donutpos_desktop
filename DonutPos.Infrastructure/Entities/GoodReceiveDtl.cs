using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class GoodReceiveDtl
{
    public string GrnId { get; set; } = null!;

    public string ItemId { get; set; } = null!;

    public decimal Qty { get; set; }

    public decimal PricePerUnit { get; set; }

    public decimal? TotalPrice { get; set; }
}
