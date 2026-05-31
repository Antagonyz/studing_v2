using System.Text.Json;
using studing.Api.Models;

namespace studing.Api.Services;

public sealed class JsonStudingRepository
{
    private readonly ILogger<JsonStudingRepository> _logger;
    private readonly string _filePath;
    private readonly SemaphoreSlim _sync = new(1, 1);
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    private ApiStorage _storage = new();

    public JsonStudingRepository(IWebHostEnvironment environment, ILogger<JsonStudingRepository> logger)
    {
        _logger = logger;
        string dataDirectory = Path.Combine(environment.ContentRootPath, "data");
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "storage.json");
    }

    public async Task InitializeAsync()
    {
        await _sync.WaitAsync();
        try
        {
            if (File.Exists(_filePath))
            {
                await using var stream = File.OpenRead(_filePath);
                _storage = await JsonSerializer.DeserializeAsync<ApiStorage>(stream, _jsonOptions) ?? new ApiStorage();
                _logger.LogInformation("Хранилище API загружено Path={Path} Users={Users} Tasks={Tasks} Results={Results}",
                    _filePath, _storage.Users.Count, _storage.Tasks.Count, _storage.LabResults.Count);
                return;
            }

            _storage.Users.Add(new StoredUser
            {
                Id = _storage.NextUserId++,
                Username = "admin",
                Password = "123",
                Role = "Admin",
                Variant = 0,
                AvailableTasks = "1,2,3,4,5,6,7"
            });

            _storage.Users.Add(new StoredUser
            {
                Id = _storage.NextUserId++,
                Username = "student",
                Password = "123",
                Role = "Student",
                Variant = 1,
                AvailableTasks = "1,2,3,4"
            });

            _storage.Tasks.Add(new StoredTask
            {
                Id = _storage.NextTaskId++,
                VariantNumber = 1,
                TaskNumber = 1,
                InputParameters = "R=10; U=220"
            });

            await SaveUnsafeAsync();
            _logger.LogInformation("Создано стартовое хранилище API Path={Path}", _filePath);
        }
        finally
        {
            _sync.Release();
        }
    }

    public async Task<List<UserDto>> GetUsersAsync()
    {
        await _sync.WaitAsync();
        try
        {
            var users = _storage.Users.Select(x => x.ToDto()).ToList();
            _logger.LogInformation("API repository: получены пользователи Count={Count}", users.Count);
            return users;
        }
        finally
        {
            _sync.Release();
        }
    }

    public async Task<UserDto?> LoginAsync(LoginRequest request)
    {
        await _sync.WaitAsync();
        try
        {
            var user = _storage.Users.FirstOrDefault(x =>
                string.Equals(x.Username, request.Username, StringComparison.OrdinalIgnoreCase) &&
                x.Password == request.Password);

            _logger.LogInformation("API repository: попытка входа Username={Username} Success={Success}",
                request.Username, user != null);

            return user?.ToDto();
        }
        finally
        {
            _sync.Release();
        }
    }

    public async Task<UserDto> CreateUserAsync(CreateUserRequest request)
    {
        await _sync.WaitAsync();
        try
        {
            var user = new StoredUser
            {
                Id = _storage.NextUserId++,
                Username = request.Username,
                Password = request.Password,
                Role = string.IsNullOrWhiteSpace(request.Role) ? "Student" : request.Role,
                Variant = request.Variant,
                AvailableTasks = request.AvailableTasks
            };

            _storage.Users.Add(user);
            await SaveUnsafeAsync();

            _logger.LogInformation("API repository: пользователь создан UserId={UserId} Username={Username}",
                user.Id, user.Username);

            return user.ToDto();
        }
        finally
        {
            _sync.Release();
        }
    }

    public async Task<UserDto?> UpdateUserAsync(int id, UpdateUserRequest request)
    {
        await _sync.WaitAsync();
        try
        {
            var user = _storage.Users.FirstOrDefault(x => x.Id == id);
            if (user == null)
            {
                _logger.LogWarning("API repository: пользователь для обновления не найден UserId={UserId}", id);
                return null;
            }

            user.Username = request.Username;
            user.Password = request.Password;
            user.Role = request.Role;
            user.Variant = request.Variant;
            user.AvailableTasks = request.AvailableTasks;

            await SaveUnsafeAsync();

            _logger.LogInformation("API repository: пользователь обновлен UserId={UserId}", id);
            return user.ToDto();
        }
        finally
        {
            _sync.Release();
        }
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        await _sync.WaitAsync();
        try
        {
            var user = _storage.Users.FirstOrDefault(x => x.Id == id);
            if (user == null)
            {
                _logger.LogWarning("API repository: пользователь для удаления не найден UserId={UserId}", id);
                return false;
            }

            _storage.Users.Remove(user);
            await SaveUnsafeAsync();

            _logger.LogInformation("API repository: пользователь удален UserId={UserId}", id);
            return true;
        }
        finally
        {
            _sync.Release();
        }
    }

    public async Task<List<TaskDto>> GetTasksForVariantAsync(int variantNumber)
    {
        await _sync.WaitAsync();
        try
        {
            var tasks = _storage.Tasks
                .Where(x => x.VariantNumber == variantNumber)
                .Select(x => new TaskDto(x.Id, x.VariantNumber, x.TaskNumber, x.InputParameters))
                .ToList();

            _logger.LogInformation("API repository: получены задания Variant={Variant} Count={Count}",
                variantNumber, tasks.Count);

            return tasks;
        }
        finally
        {
            _sync.Release();
        }
    }

    public async Task<LabResultDto> AddLabResultAsync(LabResultRequest request)
    {
        await _sync.WaitAsync();
        try
        {
            var result = new LabResultDto(
                _storage.NextLabResultId++,
                request.UserId,
                request.LabNumber,
                request.StepKey,
                request.FieldKey,
                request.Input,
                request.Status,
                DateTimeOffset.Now);

            _storage.LabResults.Add(result);
            await SaveUnsafeAsync();

            _logger.LogInformation("API repository: результат лабораторной сохранен Id={Id} UserId={UserId} Lab={LabNumber} Field={FieldKey}",
                result.Id, result.UserId, result.LabNumber, result.FieldKey);

            return result;
        }
        finally
        {
            _sync.Release();
        }
    }

    public async Task<List<LabResultDto>> GetLabResultsAsync(int? userId, int? labNumber)
    {
        await _sync.WaitAsync();
        try
        {
            IEnumerable<LabResultDto> query = _storage.LabResults;

            if (userId.HasValue)
                query = query.Where(x => x.UserId == userId.Value);

            if (labNumber.HasValue)
                query = query.Where(x => x.LabNumber == labNumber.Value);

            var results = query.OrderByDescending(x => x.CreatedAt).ToList();
            _logger.LogInformation("API repository: получены результаты лабораторных UserId={UserId} Lab={LabNumber} Count={Count}",
                userId, labNumber, results.Count);

            return results;
        }
        finally
        {
            _sync.Release();
        }
    }

    private async Task SaveUnsafeAsync()
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, _storage, _jsonOptions);
    }
}
