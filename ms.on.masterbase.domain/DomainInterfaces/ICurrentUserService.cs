namespace ms.on.domain.ServicesDomain;

public interface ICurrentUserService
{
    int UserId { get; }
    string Username { get; }
    string Email { get; }
    string FirstName { get; }
    string LastName { get; }
    string Role { get; }
    string ApplicationId { get; }
    DateTime ExpiresAt { get; }
    bool IsAuthenticated { get; }
    string FullName { get; }
} 