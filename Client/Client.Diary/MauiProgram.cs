using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace Purrleo.Applications.Diary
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
					fonts.AddFont("SourceSans3-Medium.ttf", "SourceSansMedium");
					fonts.AddFont("SourceSans3-Italic.ttf", "SourceSansItalic");
					fonts.AddFont("SourceSans3-Regular.ttf", "SourceSansRegular");
					fonts.AddFont("SourceSans3-Light.ttf", "SourceSansLight");
				});
            #if DEBUG
			builder.Logging.AddDebug();
            #endif
			return builder.Build();
		}
    }
}