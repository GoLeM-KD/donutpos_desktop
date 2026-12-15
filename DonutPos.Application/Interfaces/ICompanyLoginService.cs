using DonutPos.Application.Models;

namespace DonutPos.Application.Interfaces;

public interface ICompanyLoginService
{
    Task<CompanyLoginResult> LoginAsync(
        string username,
        string business,
        string password);
}