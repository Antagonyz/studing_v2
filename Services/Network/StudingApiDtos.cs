namespace studing.Services.Network;

public sealed record ApiPingResponse(
    string Status,
    string Application,
    DateTimeOffset ServerTime);

public sealed record ApiLoginRequest(
    string Username,
    string Password);

public sealed record ApiUserDto(
    int Id,
    string Username,
    string Role,
    int Variant,
    string AvailableTasks);

public sealed record ApiCreateUserRequest(
    string Username,
    string Password,
    string Role,
    int Variant,
    string AvailableTasks);

public sealed record ApiLabResultRequest(
    int UserId,
    int LabNumber,
    string StepKey,
    string FieldKey,
    string Input,
    string Status);
