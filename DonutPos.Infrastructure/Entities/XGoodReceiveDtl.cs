using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class XGoodReceiveDtl
{
    public string GrnId { get; set; } = null!;

    public string ItemId { get; set; } = null!;

    public int Qty { get; set; }

    public decimal PricePerUnit { get; set; }

    public decimal? TotalPrice { get; set; }
}
