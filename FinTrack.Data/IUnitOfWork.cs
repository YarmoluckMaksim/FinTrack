namespace FinTrack.Data
{
    // Jediné místo uložení změn – volá se jednou na konci metody aplikační služby
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
