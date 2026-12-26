using System;
using System.Collections.Generic;

namespace DonutPos.Infrastructure.Entities;

public partial class XUserMst
{
    public string UserId { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdateAt { get; set; }

    public bool Invo { get; set; }

    public bool Grn { get; set; }

    public bool AddItem { get; set; }

    public bool AddCus { get; set; }

    public bool AddSup { get; set; }

    public bool ChangeItem { get; set; }

    public bool SettleCredits { get; set; }

    public bool HandleUsers { get; set; }

    public bool ViewRepos { get; set; }

    public bool ActiveStatus { get; set; }

    public bool IsLogged { get; set; }
}
