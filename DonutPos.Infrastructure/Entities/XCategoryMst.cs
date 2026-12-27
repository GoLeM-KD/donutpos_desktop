using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class XCategoryMst
{
    public string CateId { get; set; } = null!;

    public string CateName { get; set; } = null!;

    public string? CateDesc { get; set; }

    public bool IsActive { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
