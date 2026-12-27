using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class XInvoiceHdr
{
    public string InvId { get; set; } = null!;

    public string CusId { get; set; } = null!;

    public string? Ref { get; set; }

    public int ItemCount { get; set; }

    public decimal? Disount { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal TotalPaid { get; set; }

    public decimal BalanceAmount { get; set; }

    public string PayType { get; set; } = null!;

    public string PlacedBy { get; set; } = null!;

    public DateTime PlacedAt { get; set; }
}
