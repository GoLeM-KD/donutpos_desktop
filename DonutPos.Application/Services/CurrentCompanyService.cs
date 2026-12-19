
namespace DonutPos.Application.Services;

public class CurrentCompanyService
{
    public string? BusinessName { get; private set; }

    public void SetCompany(string businessName)
    {
        BusinessName = businessName;
    }

    public void Clear()
    {
        BusinessName = null;
    }
}
