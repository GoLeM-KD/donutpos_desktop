using DonutPos.Application.Interfaces;
using DonutPos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using DonutPos.Application.Services;


namespace DonutPos.Infrastructure.Services
{
    public class StartupAuthenticationService : IStartupAuthenticationService
    {
        private readonly PosDbContext _db;
        private readonly CurrentCompanyService _currentCompany;
        public StartupAuthenticationService(PosDbContext db, CurrentCompanyService currentCompany)
        {
            _db = db;
            _currentCompany = currentCompany;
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
                
                _currentCompany.Clear();

                return false;
            }

            var company = await _db.ServerLoginDtls
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (company == null)
            {
                _currentCompany.Clear();
                return false;
            }

            _currentCompany.SetCompany(company.BusinessName);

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