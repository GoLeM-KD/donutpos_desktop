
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
            var companyRecords = await _db.ServerLoginDtls.ToListAsync();

            if (!companyRecords.Any())
            {
                await ResetAllUsersLoginStatusAsync();
                return false;
            }

            var companyLogin = companyRecords.First();

            DateOnly expiryDate =
                DateOnly.FromDateTime(companyLogin.ExpireAt);

            DateOnly today =
                DateOnly.FromDateTime(DateTime.UtcNow);

            if (expiryDate < today)
            {
                _db.ServerLoginDtls.RemoveRange(companyRecords);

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

            await _db.SaveChangesAsync();
        }



    }
}
