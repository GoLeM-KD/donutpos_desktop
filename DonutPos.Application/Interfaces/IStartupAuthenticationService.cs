
namespace DonutPos.Application.Interfaces
{
    public interface IStartupAuthenticationService
    {
        Task<bool> HasValidCompanyLoginAsync();
    }
}
