namespace DonutPos.Application.Interfaces;

public interface ISessionRefreshService
{
    Task<(bool Success, string? ErrorMessage)> RefreshAsync();
}