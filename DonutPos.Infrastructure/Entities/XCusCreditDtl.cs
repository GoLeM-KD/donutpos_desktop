using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class XCusCreditDtl
{
    public string CreditId { get; set; } = null!;

    public string InvId { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public decimal BalanceAmount { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
