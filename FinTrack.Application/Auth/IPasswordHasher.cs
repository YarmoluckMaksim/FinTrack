namespace FinTrack.Application.Auth
{
    // Hashování hesel (bez vlastní kryptografie)
    public interface IPasswordHasher
    {
        string Hash(string password);

        bool Verify(string passwordHash, string password);
    }
}
