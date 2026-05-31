# Studing fixed build

This version contains:

1. Main MAUI GUI project: `studing.csproj`.
2. Local HTTP API project: `studing.Api/studing.Api.csproj`.
3. Console test client: `studing.ClientTest/studing.ClientTest.csproj`.
4. File logging for GUI and API.
5. ASCII-only BAT files to avoid Windows CMD encoding errors.

## Recommended first launch

Run:

```bat
CLEAN_BUILD_CACHE.bat
```

Then start the API:

```bat
RUN_API.bat
```

Check in browser:

```text
http://localhost:5169
http://localhost:5169/api/ping
```

Then start the GUI:

```bat
RUN_GUI_WINDOWS.bat
```

Or start API and GUI together:

```bat
RUN_API_AND_GUI.bat
```

Console API test:

```bat
RUN_CLIENT_TEST.bat
```

## Manual commands

API:

```bat
dotnet run --project studing.Api\studing.Api.csproj
```

GUI build:

```bat
dotnet build studing.csproj -f net10.0-windows10.0.19041.0 -p:WindowsPackageType=None
```

GUI run through MSBuild target, if needed:

```bat
dotnet build -t:Run -f net10.0-windows10.0.19041.0 -p:WindowsPackageType=None studing.csproj
```

Console client:

```bat
dotnet run --project studing.ClientTest\studing.ClientTest.csproj
```

Console client for another PC in local network:

```bat
dotnet run --project studing.ClientTest\studing.ClientTest.csproj -- http://192.168.1.20:5169
```

## Default users

```text
admin / 123
student / 123
```

## Logs

API logs:

```text
studing.Api\logs\api-yyyy-MM-dd.log
```

GUI logs:

```text
%LOCALAPPDATA%\studing\logs\maui-yyyy-MM-dd.log
```

## Main HTTP endpoints

```http
GET  /api/ping
GET  /api/users
POST /api/users/login
POST /api/users
PUT  /api/users/{id}
DELETE /api/users/{id}
GET  /api/tasks/{variantNumber}
GET  /api/labs/{labNumber}/variant/{variant}
POST /api/lab-results
GET  /api/lab-results?userId=1&labNumber=1
GET  /api/logs/recent?lines=50
```
