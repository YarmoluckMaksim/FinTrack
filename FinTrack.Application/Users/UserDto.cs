namespace FinTrack.Application.Users
{
    // Údaje o uživateli pro prezentační vrstvu
    public record UserDto(int Id, string Email, string DisplayName, string DefaultCurrency);
}
