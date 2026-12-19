
using DonutPos.Application.Interfaces;
using DonutPos.Application.Models;
using DonutPos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DonutPos.Infrastructure.Services;

public class UserLoginService : IUserLoginService
{
    private readonly PosDbContext _db;

    public UserLoginService(PosDbContext db)
    {
        _db = db;
    }

    public async Task<UserLoginResult> LoginAsync(
        string username,
        string password)
    {
        var user = await _db.UserMsts
            .FirstOrDefaultAsync(u => u.Username == username.Trim());

        if (user == null)
        {
            return new UserLoginResult
            {
                Success = false,
                ErrorMessage = "Invalid username or password."
            };
        }

        if (!user.ActiveStatus)
        {
            return new UserLoginResult
            {
                Success = false,
                ErrorMessage = "This account is inactive. Contact your administrator."
            };
        }

        bool passwordValid = BCrypt.Net.BCrypt.Verify(
            password,
            user.Password);

        if (!passwordValid)
        {
            return new UserLoginResult
            {
                Success = false,
                ErrorMessage = "Invalid username or password."
            };
        }

        user.IsLogged = true;

        await _db.SaveChangesAsync();


        return new UserLoginResult
        {
            Success = true,
            UserId = user.UserId,
            Username = user.Username,

            Invo = user.Invo,
            Grn = user.Grn,
            AddItem = user.AddItem,
            ChangeItem = user.ChangeItem,
            AddCus = user.AddCus,
            AddSup = user.AddSup,
            SettleCredits = user.SettleCredits,
            HandleUsers = user.HandleUsers
        };

    }
}
