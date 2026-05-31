using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using studing.Services;
using studing.Services.Logging;
using studing.Services.Network;
using studing.View;
using studing.View.Labs;
using studing.ViewModels;
using studing.ViewModels.Labs;

namespace studing
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSkiaSharp()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Logging.SetMinimumLevel(LogLevel.Information);
            builder.Logging.AddFile(options =>
            {
                options.DirectoryPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "studing",
                    "logs");
                options.FileNamePrefix = "maui";
                options.MinimumLevel = LogLevel.Information;
            });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            RegisterServices(builder.Services);

            var app = builder.Build();
            RegisterGlobalExceptionLogging(app);

            var startupLogger = app.Services
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger("ApplicationStartup");
            startupLogger.LogInformation("MAUI-приложение studing запущено. Папка логов: {LogDirectory}",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "studing", "logs"));

            return app;
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddSingleton<LocalDbService>();
            services.AddSingleton<ILabSessionService, LabSessionService>();
            services.AddSingleton<IVariantGenerator, VariantGenerator>();

            services.AddSingleton(new StudingApiOptions
            {
                BaseUrl = "http://localhost:5169"
            });
            services.AddSingleton<StudingApiClient>();

            services.AddTransient<MainViewModel>();
            services.AddTransient<MainPage>();

            services.AddTransient<AdminViewModel>();
            services.AddTransient<AdminPage>();

            services.AddTransient<StudentViewModel>();
            services.AddTransient<MenuPage1>();

            services.AddTransient<Lab1ViewModel>();
            services.AddTransient<Lab2ViewModel>();
            services.AddTransient<Lab3ViewModel>();
            services.AddTransient<Lab4ViewModel>();
            services.AddTransient<LabCalculationViewModel>();

            services.AddTransient<Lab1Page>();
            services.AddTransient<Lab2Page>();
            services.AddTransient<Lab3Page>();
            services.AddTransient<Lab4Page>();
            services.AddTransient<LabCalculationPage>();
        }

        private static void RegisterGlobalExceptionLogging(MauiApp app)
        {
            var logger = app.Services
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger("GlobalExceptions");

            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            {
                if (args.ExceptionObject is Exception exception)
                {
                    logger.LogCritical(exception, "Необработанное исключение уровня AppDomain");
                }
                else
                {
                    logger.LogCritical("Необработанное исключение уровня AppDomain: {ExceptionObject}", args.ExceptionObject);
                }
            };

            TaskScheduler.UnobservedTaskException += (_, args) =>
            {
                logger.LogCritical(args.Exception, "Необработанное исключение в фоновой задаче");
                args.SetObserved();
            };
        }
    }
}
