using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class XCusCreditTrn
{
    public string SettleId { get; set; } = null!;

    public string CreditId { get; set; } = null!;

    public decimal SettleAmount { get; set; }

    public string PayType { get; set; } = null!;

    public string PaidBy { get; set; } = null!;

    public DateTime PaidAt { get; set; }
}
