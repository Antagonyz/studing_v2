using Microsoft.Extensions.Logging;
using SQLite;
using studing.Model;

namespace studing.Services
{
    public class LocalDbService
    {
        private readonly ILogger<LocalDbService>? _logger;
        private SQLiteAsyncConnection? _db;

        public LocalDbService(ILogger<LocalDbService>? logger = null)
        {
            _logger = logger;
        }

        private async Task InitAsync()
        {
            if (_db is not null)
                return;

            try
            {
                _logger?.LogInformation("Инициализация локальной БД. Path={DatabasePath}", DbConstants.DatabasePath);

                var encryptionKey = "MySuperSecretKey_123!";
                var options = new SQLiteConnectionString(DbConstants.DatabasePath, true, key: encryptionKey);
                _db = new SQLiteAsyncConnection(options);

                await _db.CreateTableAsync<User>();
                await _db.CreateTableAsync<TaskData>();

                var count = await _db.Table<User>().CountAsync();
                if (count == 0)
                {
                    var admin = new User
                    {
                        Username = "admin",
                        Password = "123",
                        Role = "Admin",
                        Variant = 0,
                        AvailableTasks = "1,2,3,4,5,6,7"
                    };

                    await _db.InsertAsync(admin);
                    _logger?.LogInformation("Создан стартовый администратор Username={Username}", admin.Username);

                    await _db.InsertAsync(new TaskData
                    {
                        VariantNumber = 1,
                        TaskNumber = 1,
                        InputParameters = "R=10; U=220"
                    });

                    _logger?.LogInformation("Добавлены стартовые данные задания Variant=1 Task=1");
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка инициализации локальной БД");
                throw;
            }
        }

        public async Task<bool> RegisterUserAsync(User newUser)
        {
            await InitAsync();

            try
            {
                _logger?.LogInformation("Регистрация пользователя Username={Username} Role={Role} Variant={Variant}",
                    newUser.Username, newUser.Role, newUser.Variant);

                await _db!.InsertAsync(newUser);
                return true;
            }
            catch (SQLiteException ex)
            {
                _logger?.LogWarning(ex, "Пользователь не зарегистрирован Username={Username}", newUser.Username);
                return false;
            }
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            await InitAsync();

            try
            {
                _logger?.LogInformation("Попытка входа Username={Username}", username);

                var user = await _db!.Table<User>()
                    .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

                if (user == null)
                    _logger?.LogWarning("Неуспешный вход Username={Username}", username);
                else
                    _logger?.LogInformation("Успешный вход UserId={UserId} Username={Username} Role={Role}",
                        user.Id, user.Username, user.Role);

                return user;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка авторизации Username={Username}", username);
                throw;
            }
        }

        public async Task<List<User>> GetUsersAsync()
        {
            await InitAsync();

            try
            {
                var users = await _db!.Table<User>().ToListAsync();
                _logger?.LogInformation("Получен список пользователей Count={Count}", users.Count);
                return users;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка получения списка пользователей");
                throw;
            }
        }

        public async Task UpdateUserAsync(User user)
        {
            await InitAsync();

            try
            {
                await _db!.UpdateAsync(user);
                _logger?.LogInformation("Обновлен пользователь UserId={UserId} Username={Username} Role={Role} Variant={Variant} Tasks={Tasks}",
                    user.Id, user.Username, user.Role, user.Variant, user.AvailableTasks);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка обновления пользователя UserId={UserId}", user.Id);
                throw;
            }
        }

        public async Task DeleteUserAsync(User user)
        {
            await InitAsync();

            try
            {
                await _db!.DeleteAsync(user);
                _logger?.LogInformation("Удален пользователь UserId={UserId} Username={Username}", user.Id, user.Username);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка удаления пользователя UserId={UserId}", user.Id);
                throw;
            }
        }

        public async Task AddTaskDataAsync(TaskData data)
        {
            await InitAsync();

            try
            {
                await _db!.InsertAsync(data);
                _logger?.LogInformation("Добавлены данные задания Variant={Variant} Task={Task}",
                    data.VariantNumber, data.TaskNumber);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка добавления данных задания Variant={Variant} Task={Task}",
                    data.VariantNumber, data.TaskNumber);
                throw;
            }
        }

        public async Task<List<TaskData>> GetTasksForVariantAsync(int variantNumber)
        {
            await InitAsync();

            try
            {
                var tasks = await _db!.Table<TaskData>()
                    .Where(t => t.VariantNumber == variantNumber)
                    .ToListAsync();

                _logger?.LogInformation("Получены задания для варианта Variant={Variant} Count={Count}",
                    variantNumber, tasks.Count);

                return tasks;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка получения заданий для варианта Variant={Variant}", variantNumber);
                throw;
            }
        }

        public async Task<TaskData?> GetSpecificTaskAsync(int variantNumber, int taskNumber)
        {
            await InitAsync();

            try
            {
                var task = await _db!.Table<TaskData>()
                    .FirstOrDefaultAsync(t => t.VariantNumber == variantNumber && t.TaskNumber == taskNumber);

                _logger?.LogInformation("Запрошено задание Variant={Variant} Task={Task} Found={Found}",
                    variantNumber, taskNumber, task != null);

                return task;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка получения задания Variant={Variant} Task={Task}",
                    variantNumber, taskNumber);
                throw;
            }
        }

        public async Task AddUserAsync(User user)
        {
            await InitAsync();

            try
            {
                await _db!.InsertAsync(user);
                _logger?.LogInformation("Добавлен пользователь UserId={UserId} Username={Username} Role={Role} Variant={Variant}",
                    user.Id, user.Username, user.Role, user.Variant);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка добавления пользователя Username={Username}", user.Username);
                throw;
            }
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            await InitAsync();

            try
            {
                var user = await _db!.Table<User>().Where(u => u.Id == id).FirstOrDefaultAsync();
                _logger?.LogInformation("Запрошен пользователь UserId={UserId} Found={Found}", id, user != null);
                return user;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка получения пользователя UserId={UserId}", id);
                throw;
            }
        }
    }
}
