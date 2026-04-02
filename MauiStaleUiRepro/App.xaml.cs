using Microsoft.Extensions.DependencyInjection;
using MauiStaleUiRepro.Views;

namespace MauiStaleUiRepro;

public partial class App : Application
{
	private readonly IServiceProvider _serviceProvider;

	public App(IServiceProvider serviceProvider)
	{
		InitializeComponent();
		_serviceProvider = serviceProvider;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var pageA = _serviceProvider.GetRequiredService<PageA>();
		return new Window(new NavigationPage(pageA));
	}
}