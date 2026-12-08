using FinTrack.Data;

namespace FinTrack.Application.Database
{
    // Inicializace databáze přes abstrakci datové vrstvy
    internal class DatabaseInitializer : IDatabaseInitializer
    {
        private readonly IDataInitializer _dataInitializer;

        public DatabaseInitializer(IDataInitializer dataInitializer)
        {
            _dataInitializer = dataInitializer;
        }

        public void Initialize()
        {
            _dataInitializer.EnsureCreatedAndSeed();
        }
    }
}
