using DonutPos.Application.Models;

namespace DonutPos.Application.Interfaces;

public interface IUserLoginService
{
    Task<UserLoginResult> LoginAsync(
        string username,
        string password);
}