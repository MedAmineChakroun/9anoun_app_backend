namespace _9anoun_backend.DTO
{
    public record AuthResponse(
    string Token,
    DateTime ExpiresAt,
    string UserId,
    string Email,
    string FullName,
    IList<string> Roles);
}
