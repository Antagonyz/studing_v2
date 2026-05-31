namespace studing.Api.Models;

public sealed record PingResponse(
    string Status,
    string Application,
    DateTimeOffset ServerTime);

public sealed record LoginRequest(
    string Username,
    string Password);

public sealed record CreateUserRequest(
    string Username,
    string Password,
    string Role,
    int Variant,
    string AvailableTasks);

public sealed record UpdateUserRequest(
    string Username,
    string Password,
    string Role,
    int Variant,
    string AvailableTasks);

public sealed record UserDto(
    int Id,
    string Username,
    string Role,
    int Variant,
    string AvailableTasks);

public sealed record TaskDto(
    int Id,
    int VariantNumber,
    int TaskNumber,
    string InputParameters);

public sealed record LabResultRequest(
    int UserId,
    int LabNumber,
    string StepKey,
    string FieldKey,
    string Input,
    string Status);

public sealed record LabResultDto(
    int Id,
    int UserId,
    int LabNumber,
    string StepKey,
    string FieldKey,
    string Input,
    string Status,
    DateTimeOffset CreatedAt);

public sealed class StoredUser
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "Student";
    public int Variant { get; set; }
    public string AvailableTasks { get; set; } = "1,2,3,4";

    public UserDto ToDto() => new(Id, Username, Role, Variant, AvailableTasks);
}

public sealed class StoredTask
{
    public int Id { get; set; }
    public int VariantNumber { get; set; }
    public int TaskNumber { get; set; }
    public string InputParameters { get; set; } = "";
}

public sealed class ApiStorage
{
    public int NextUserId { get; set; } = 1;
    public int NextTaskId { get; set; } = 1;
    public int NextLabResultId { get; set; } = 1;
    public List<StoredUser> Users { get; set; } = new();
    public List<StoredTask> Tasks { get; set; } = new();
    public List<LabResultDto> LabResults { get; set; } = new();
}
