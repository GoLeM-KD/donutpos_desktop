
using DonutPos.Application.Interfaces;
using DonutPos.Application.Models;
using DonutPos.Application.Services;
using DonutPos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DonutPos.Infrastructure.Services;

public class SessionRefreshService : ISessionRefreshService
{
    private readonly PosDbContext _db;
    private readonly CurrentUserService _currentUser;
    private readonly CurrentCompanyService _currentCompany;

    public SessionRefreshService(
        PosDbContext db,
        CurrentUserService currentUser,
        CurrentCompanyService currentCompany)
    {
        _db = db;
        _currentUser = currentUser;
        _currentCompany = currentCompany;
    }

    public async Task<(bool Success, string? ErrorMessage)> RefreshAsync()
    {
        try
        {
            string? userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return (false, "No employee is currently logged in.");
            }

            var companyStatus = await _db.CompanyLoginStatuses
                .FromSqlRaw(@"
                    SELECT
                        CASE
                            WHEN (
                                GETUTCDATE() AT TIME ZONE 'UTC'
                                AT TIME ZONE 'Sri Lanka Standard Time'
                            ) >= expireAT
                            THEN 1
                            ELSE 0
                        END AS isExpired
                    FROM SERVER_LOGIN_DTL
                ")
                .AsNoTracking()
                .ToListAsync();

            if (!companyStatus.Any() || companyStatus.First().IsExpired == 1)
            {
                return (false, "Company login is missing or expired. Please log in again.");
            }

            var company = await _db.ServerLoginDtls
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (company == null)
            {
                return (false, "Company information could not be found.");
            }

            var user = await _db.UserMsts
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                return (false, "Your employee account could not be found.");
            }

            if (!user.ActiveStatus)
            {
                return (false, "Your employee account is inactive.");
            }

            _currentCompany.SetCompany(company.BusinessName);

            _currentUser.SetCurrentUser(new UserLoginResult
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
            });

            return (true, null);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"SESSION REFRESH ERROR: {ex}");

            return (false, "Could not refresh session data. Please try again.");
        }
    }
}
