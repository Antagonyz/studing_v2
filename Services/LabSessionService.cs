using Microsoft.Extensions.Logging;
using studing.Model.Labs;

namespace studing.Services
{
    public class LabSessionService : ILabSessionService
    {
        private readonly ILogger<LabSessionService>? _logger;
        private readonly Dictionary<string, object> _storage = new();

        public LabSessionService(ILogger<LabSessionService>? logger = null)
        {
            _logger = logger;
        }

        private static string GetKey(int userId, int labNumber) => $"{userId}_{labNumber}";

        public LabSession<T>? Get<T>(int userId, int labNumber)
        {
            string key = GetKey(userId, labNumber);

            if (_storage.TryGetValue(key, out var value) && value is LabSession<T> typed)
            {
                _logger?.LogInformation("Сессия лабораторной найдена UserId={UserId} Lab={LabNumber}", userId, labNumber);
                return typed;
            }

            _logger?.LogInformation("Сессия лабораторной не найдена UserId={UserId} Lab={LabNumber}", userId, labNumber);
            return null;
        }

        public void Save<T>(LabSession<T> session)
        {
            _storage[GetKey(session.UserId, session.LabNumber)] = session;
            _logger?.LogInformation("Сессия лабораторной сохранена UserId={UserId} Lab={LabNumber} Variant={Variant} Completed={Completed}",
                session.UserId, session.LabNumber, session.Variant, session.IsCompleted);
        }

        public void Clear(int userId, int labNumber)
        {
            bool removed = _storage.Remove(GetKey(userId, labNumber));
            _logger?.LogInformation("Сессия лабораторной очищена UserId={UserId} Lab={LabNumber} Removed={Removed}",
                userId, labNumber, removed);
        }
    }
}
