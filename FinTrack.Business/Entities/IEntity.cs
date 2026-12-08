namespace FinTrack.Business.Entities
{
    // Společné rozhraní všech entit
    public interface IEntity
    {
        int Id { get; }
        DateTime CreatedAt { get; }
    }
}
