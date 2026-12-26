using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class XGoodReceiveHdr
{
    public string GrnId { get; set; } = null!;

    public string SupId { get; set; } = null!;

    public string? Ref { get; set; }

    public int ItemCount { get; set; }

    public string PayType { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public decimal TotalPaid { get; set; }

    public decimal Balance { get; set; }

    public string PlacedBy { get; set; } = null!;

    public DateTime GrnDate { get; set; }
}
