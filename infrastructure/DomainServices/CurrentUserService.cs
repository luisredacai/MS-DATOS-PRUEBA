using Microsoft.AspNetCore.Http;
using domain.DomainInterfaces;

namespace infrastructure.DomainServices;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        this.httpContextAccessor = httpContextAccessor;
    }

    public int UserId => GetItemAsInt("UserId");
    public string Username => GetItemAsString("Username");
    public string Email => GetItemAsString("Email");
    public string FirstName => GetItemAsString("FirstName");
    public string LastName => GetItemAsString("LastName");
    public string Role => GetItemAsString("Role");
    public string ApplicationId => GetItemAsString("ApplicationId");
    public DateTime ExpiresAt => GetItemAsDateTime("ExpiresAt");
    public bool IsAuthenticated => httpContextAccessor.HttpContext?.Items.ContainsKey("UserId") == true;
    public string FullName => $"{FirstName} {LastName}".Trim();

    private string GetItemAsString(string key)
    {
        object? value = httpContextAccessor.HttpContext?.Items[key];
        string result = value?.ToString() ?? string.Empty;
        return result;
    }

    private int GetItemAsInt(string key)
    {
        object? value = httpContextAccessor.HttpContext?.Items[key];
        int result = value != null && int.TryParse(value.ToString(), out int parsed) ? parsed : 0;
        return result;
    }

    private DateTime GetItemAsDateTime(string key)
    {
        object? value = httpContextAccessor.HttpContext?.Items[key];
        DateTime result = value != null && DateTime.TryParse(value.ToString(), out DateTime parsed) ? parsed : DateTime.MinValue;
        return result;
    }
} 