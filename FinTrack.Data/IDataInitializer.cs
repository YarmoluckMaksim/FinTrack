namespace FinTrack.Data
{
    // Vytvoření schématu a seed – EF zůstává skryté uvnitř Data
    public interface IDataInitializer
    {
        // Hash hesla demo uživatele dodává Application (Data nedělá kryptografii)
        void EnsureCreatedAndSeed(string demoPasswordHash);
    }
}
