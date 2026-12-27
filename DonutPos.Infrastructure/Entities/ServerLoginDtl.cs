using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class ServerLoginDtl
{
    public string Jwt { get; set; } = null!;

    public string BusinessName { get; set; } = null!;

    public string ContactNo { get; set; } = null!;

    public string Address { get; set; } = null!;

    public DateOnly ExpireAt { get; set; }

    public string? Jwt2 { get; set; }
}
