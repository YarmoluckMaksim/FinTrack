namespace FinTrack.Application.Common
{
    // Výsledek aplikační operace; chyba = lokalizační klíč ERR_…
    public class ServiceResult<T>
    {
        private ServiceResult(T? value, string? errorKey)
        {
            Value = value;
            ErrorKey = errorKey;
        }

        public T? Value { get; }

        public string? ErrorKey { get; }

        public bool Succeeded => ErrorKey is null;

        public static ServiceResult<T> Success(T value) => new(value, null);

        public static ServiceResult<T> Failure(string errorKey) => new(default, errorKey);
    }
}
