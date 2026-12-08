namespace FinTrack.Business.Exceptions
{
    // Porušení obchodního pravidla
    public class DomainException : Exception
    {
        public DomainException(string message)
            : base(message)
        {
        }
    }
}
