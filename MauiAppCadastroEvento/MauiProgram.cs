using Microsoft.Extensions.Logging;

namespace MauiAppCadastroEvento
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
                    fonts.AddFont("Karla-Bold.ttf", "KarlaBold");
                    fonts.AddFont("Karla-ExtraBold.ttf", "KarlaExtraBold");
                    fonts.AddFont("Karla-Medium.ttf", "KarlaMedium");
                    fonts.AddFont("Karla-Regular.ttf", "KarlaRegular");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
