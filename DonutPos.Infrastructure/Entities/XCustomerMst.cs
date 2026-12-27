using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class XCustomerMst
{
    public string CusId { get; set; } = null!;

    public string CusName { get; set; } = null!;

    public string AddressLine01 { get; set; } = null!;

    public string AddressLine02 { get; set; } = null!;

    public string AddressLine03 { get; set; } = null!;

    public string? Email { get; set; }

    public string ContactNo { get; set; } = null!;
}
