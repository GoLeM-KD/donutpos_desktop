using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class ServerLoginDtl
{
    public string Jwt { get; set; } = null!;

    public string BusinessName { get; set; } = null!;

    public string ContactNo { get; set; } = null!;

    public string Address { get; set; } = null!;

    public DateTime ExpireAt { get; set; }

}
