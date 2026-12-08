namespace FinTrack.Application.Database
{
    // Inicializace databáze při startu aplikace
    public interface IDatabaseInitializer
    {
        void Initialize();
    }
}
