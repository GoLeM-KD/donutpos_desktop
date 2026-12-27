
using System.Net.Http;
using System.Text.Json;
using DonutPos.Application.Interfaces;
using DonutPos.Application.Models;
using DonutPos.Infrastructure.Data;
using DonutPos.Infrastructure.Entities;
using DonutPos.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DonutPos.Infrastructure.Services;

public class CompanyLoginService : ICompanyLoginService
{
    private readonly HttpClient _httpClient;
    private readonly PosDbContext _db;

    private const string LoginUrl =
        "https://pos.donutsql.com/api/pos/auth/databaseLogin";

    public CompanyLoginService(
        HttpClient httpClient,
        PosDbContext db)
    {
        _httpClient = httpClient;
        _db = db;
    }

    public async Task<CompanyLoginResult> LoginAsync(
        string username,
        string business,
        string password)
    {
        try
        {
            using var formData = new MultipartFormDataContent();

            formData.Add(
                new StringContent(username.Trim()),
                "username");

            formData.Add(
                new StringContent(business.Trim()),
                "business");

            formData.Add(
                new StringContent(password),
                "password");

            using var response = await _httpClient.PostAsync(
                LoginUrl,
                formData);

            string json = await response.Content.ReadAsStringAsync();

            var apiResult =
                JsonSerializer.Deserialize<CompanyLoginApiResponse>(
                    json);

            if (apiResult == null)
            {
                return new CompanyLoginResult
                {
                    Success = false,
                    ErrorMessage = "Invalid response from server."
                };
            }

            if (!response.IsSuccessStatusCode || !apiResult.Success)
            {
                return new CompanyLoginResult
                {
                    Success = false,
                    ErrorMessage = apiResult.Message
                        ?? apiResult.Error
                        ?? $"Company login failed. Server status: {(int)response.StatusCode}"
                };
            }

            if (string.IsNullOrWhiteSpace(apiResult.Token) ||
                apiResult.Details == null ||
                string.IsNullOrWhiteSpace(apiResult.Details.BusinessName))
            {
                return new CompanyLoginResult
                {
                    Success = false,
                    ErrorMessage = "The server returned incomplete company information."
                };
            }

            var details = apiResult.Details;

            DateOnly expiryDate = DateOnly.FromDateTime(details.ExpiresAt.UtcDateTime);

            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var existingRecords = await _db.ServerLoginDtls.ToListAsync();

            _db.ServerLoginDtls.RemoveRange(existingRecords);

            await _db.SaveChangesAsync();

            var companyLogin = new ServerLoginDtl
            {
                Jwt = apiResult.Token,
                BusinessName = details.BusinessName,
                ContactNo = details.ContactNo ?? "No-contact",
                Address = details.Address ?? "No-Address",
                ExpireAt = expiryDate,
                Jwt2 = BCrypt.Net.BCrypt.HashPassword(expiryDate.ToString())
            };

            _db.ServerLoginDtls.Add(companyLogin);

            await _db.SaveChangesAsync();

            await transaction.CommitAsync();


            return new CompanyLoginResult
            {
                Success = true,
                Token = apiResult.Token,
                BusinessName = details.BusinessName,
                ContactNo = details.ContactNo,
                Address = details.Address,
                ExpireAt = expiryDate,
            };
        }
        catch (HttpRequestException)
        {
            return new CompanyLoginResult
            {
                Success = false,
                ErrorMessage = "Cannot connect to DonutSQL. Check your internet connection."
            };
        }
        catch (TaskCanceledException)
        {
            return new CompanyLoginResult
            {
                Success = false,
                ErrorMessage = "The company login request timed out."
            };
        }
        catch (JsonException)
        {
            return new CompanyLoginResult
            {
                Success = false,
                ErrorMessage = "Could not read the server response."
            };
        }
        catch (Exception err)
        {
            Debug.WriteLine($"COMPANY LOGIN ERROR (SERVICE)...:", err.ToString());
            return new CompanyLoginResult
            {
                Success = false,
                ErrorMessage = "An unexpected error occurred during company login."
            };
        }
    }
}
