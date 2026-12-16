using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class ZRepoDailySummary
{
    public decimal? TotalSales { get; set; }

    public int? TotalSalesCount { get; set; }

    public decimal? CashSales { get; set; }

    public int? CashSalesCount { get; set; }

    public decimal? CreditSales { get; set; }

    public int? CreditSalesCount { get; set; }

    public decimal? TotalGrns { get; set; }

    public int? TotalGrnsCount { get; set; }

    public decimal? CashGrn { get; set; }

    public int? CashGrnCount { get; set; }

    public decimal? CreditGrn { get; set; }

    public int? CreditGrnCount { get; set; }

    public decimal? TotalCusCredSettle { get; set; }

    public int? TotalCusCredSettleCount { get; set; }

    public decimal? TotalSupCredSettle { get; set; }

    public int? TotalSupCredSettleCount { get; set; }
}
