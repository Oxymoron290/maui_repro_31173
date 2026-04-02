using Microsoft.Extensions.Logging;
using MauiStaleUiRepro.Services;
using MauiStaleUiRepro.ViewModels;
using MauiStaleUiRepro.Views;

namespace MauiStaleUiRepro;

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

		// Services
		builder.Services.AddSingleton<SharedDataService>();
		builder.Services.AddSingleton<INavigationService, NavigationService>();

		// ViewModels
		builder.Services.AddTransient<PageAViewModel>();
		builder.Services.AddTransient<PageBViewModel>();

		// Pages
		builder.Services.AddTransient<PageA>();
		builder.Services.AddTransient<PageB>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
