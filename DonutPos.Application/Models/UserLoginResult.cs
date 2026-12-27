
namespace DonutPos.Application.Models;

public class UserLoginResult
{
    public bool Success { get; set; }

    public string? ErrorMessage { get; set; }

    public string? UserId { get; set; }

    public string? Username { get; set; }

    public bool Invo { get; set; }

    public bool Grn { get; set; }

    public bool AddItem { get; set; }

    public bool ChangeItem { get; set; }

    public bool AddCus { get; set; }

    public bool AddSup { get; set; }

    public bool SettleCredits { get; set; }

    public bool HandleUsers { get; set; }
}
