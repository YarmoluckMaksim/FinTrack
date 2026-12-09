using FinTrack.Data.Seed;

namespace FinTrack.Data
{
    // Bez migrací: EnsureCreated + testovací data
    internal class DataInitializer : IDataInitializer
    {
        private readonly FinTrackDbContext _context;

        public DataInitializer(FinTrackDbContext context)
        {
            _context = context;
        }

        public void EnsureCreatedAndSeed(string demoPasswordHash)
        {
            _context.Database.EnsureCreated();
            DbSeeder.Seed(_context, demoPasswordHash);
        }
    }
}
