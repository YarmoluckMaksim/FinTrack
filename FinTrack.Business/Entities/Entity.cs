namespace FinTrack.Business.Entities
{
    // Základní třída entity s identitou a časem vytvoření
    public abstract class Entity : IEntity
    {
        public int Id { get; protected set; }

        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    }
}
