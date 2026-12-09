namespace FinTrack.Application.Auth
{
    // Přihlášený uživatel aktuálního požadavku (implementace ve Web)
    public interface ICurrentUser
    {
        int Id { get; }

        string Email { get; }
    }
}
