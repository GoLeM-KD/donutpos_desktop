using DonutPos.Application.Interfaces;
using DonutPos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DonutPos.Infrastructure.Services
{
    public class StartupAuthenticationService : IStartupAuthenticationService
    {
        private readonly PosDbContext _db;

        public StartupAuthenticationService(PosDbContext db)
        {
            _db = db;
        }

        public async Task<bool> HasValidCompanyLoginAsync()
        {
            var companyRecords = await _db.CompanyLoginStatuses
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
                .ToListAsync();

            if (!companyRecords.Any())
                return false;

            if (companyRecords.First().IsExpired == 1)
            {

                await ResetAllUsersLoginStatusAsync();

                await _db.SaveChangesAsync();

                return false;
            }

            return true;
        }

        private async Task ResetAllUsersLoginStatusAsync()
        {
            var users = await _db.UserMsts.ToListAsync();

            foreach (var user in users)
            {
                user.IsLogged = false;
            }
        }
    }
}