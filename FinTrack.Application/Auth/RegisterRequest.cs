namespace FinTrack.Application.Auth
{
    // Vstup registrace
    public record RegisterRequest(string Email, string Password, string DisplayName);
}
