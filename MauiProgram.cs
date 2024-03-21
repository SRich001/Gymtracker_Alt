using CommunityToolkit.Maui;
using GymTracker.ViewModels;
using GymTracker.Views;
using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;

namespace GymTracker
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder

                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<HomePage>();
            builder.Services.AddSingleton<HomeViewModel>();

            builder.Services.AddTransient<EntryPage>();
            builder.Services.AddTransient<EntryViewModel>();

            builder.Services.AddTransient<EditPage>();
            builder.Services.AddTransient<EditViewModel>();

            return builder.Build();
        }
    }
}
