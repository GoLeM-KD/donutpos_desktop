using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class ZRepoProfitSummary
{
    public decimal? TotalSales { get; set; }

    public decimal? CashSales { get; set; }

    public decimal? CreditSales { get; set; }

    public decimal? CostOfItems { get; set; }

    public decimal? Profit { get; set; }
}
