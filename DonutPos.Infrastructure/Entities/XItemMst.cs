using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class XItemMst
{
    public string ItemId { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public string? SinName { get; set; }

    public decimal BuyPrice { get; set; }

    public decimal SellPrice { get; set; }

    public decimal Qty { get; set; }

    public string CateId { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string CreatedBy { get; set; } = null!;

    public bool ActiveStatus { get; set; }

    public string? Barcode { get; set; }

    public bool IsWeighted { get; set; }
}
