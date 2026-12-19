
using DonutPos.Application.Models;

namespace DonutPos.Application.Services;

public class CurrentUserService
{
    public string? UserId { get; private set; }
    public string? Username { get; private set; }

    public bool Invo { get; private set; }
    public bool Grn { get; private set; }
    public bool AddItem { get; private set; }
    public bool ChangeItem { get; private set; }
    public bool AddCus { get; private set; }
    public bool AddSup { get; private set; }
    public bool SettleCredits { get; private set; }
    public bool HandleUsers { get; private set; }

    public bool IsAuthenticated { get; private set; }

    public void SetCurrentUser(UserLoginResult user)
    {
        if (!user.Success)
            throw new InvalidOperationException("Cannot create a session for an unsuccessful login.");

        UserId = user.UserId;
        Username = user.Username;

        Invo = user.Invo;
        Grn = user.Grn;
        AddItem = user.AddItem;
        ChangeItem = user.ChangeItem;
        AddCus = user.AddCus;
        AddSup = user.AddSup;
        SettleCredits = user.SettleCredits;
        HandleUsers = user.HandleUsers;

        IsAuthenticated = true;
    }

    public void Clear()
    {
        UserId = null;
        Username = null;

        Invo = false;
        Grn = false;
        AddItem = false;
        ChangeItem = false;
        AddCus = false;
        AddSup = false;
        SettleCredits = false;
        HandleUsers = false;

        IsAuthenticated = false;
    }
}
