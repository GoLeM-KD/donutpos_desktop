using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class XSupCreditDtl
{
    public string CreditId { get; set; } = null!;

    public string GrnId { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public decimal BalanceAmount { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
