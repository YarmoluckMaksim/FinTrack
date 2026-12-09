using FinTrack.Application.Auth;
using FinTrack.Data;

namespace FinTrack.Application.Database
{
    // Inicializace databáze přes abstrakci datové vrstvy
    internal class DatabaseInitializer : IDatabaseInitializer
    {
        // Heslo demo uživatele (demo@fintrack.cz)
        private const string DemoPassword = "Demo123!";

        private readonly IDataInitializer _dataInitializer;
        private readonly IPasswordHasher _passwordHasher;

        public DatabaseInitializer(IDataInitializer dataInitializer, IPasswordHasher passwordHasher)
        {
            _dataInitializer = dataInitializer;
            _passwordHasher = passwordHasher;
        }

        public void Initialize()
        {
            _dataInitializer.EnsureCreatedAndSeed(_passwordHasher.Hash(DemoPassword));
        }
    }
}
