using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class ZRepoSalesOfAnItem
{
    public string? ShopName { get; set; }

    public string? ShopAddress { get; set; }

    public int? Qty { get; set; }
}
