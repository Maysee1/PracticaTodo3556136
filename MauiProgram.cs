using Microsoft.Extensions.Logging;
using PracticaTodo3556136.Data;
using PracticaTodo3556136.Views;

namespace PracticaTodo3556136
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            // ✅ Registrar servicios en orden correcto
            builder.Services.AddSingleton<TodoItemDatabase>();
            builder.Services.AddSingleton<AppShell>();      // ✅ AGREGAR ESTO
            builder.Services.AddSingleton<TodoListPage>();
            builder.Services.AddTransient<TodoItemPage>();

            return builder.Build();
        }
    }
}
