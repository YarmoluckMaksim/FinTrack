namespace FinTrack.Data
{
    // Vytvoření schématu a seed – EF zůstává skryté uvnitř Data
    public interface IDataInitializer
    {
        void EnsureCreatedAndSeed();
    }
}
