namespace MauiStaleUiRepro.Services;

public interface INavigationService
{
    Task PushAsync<TPage>() where TPage : Page;
    Task PopAsync();
}

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    private INavigation Navigation =>
        Application.Current!.Windows[0].Page!.Navigation;

    public async Task PushAsync<TPage>() where TPage : Page
    {
        var page = _serviceProvider.GetRequiredService<TPage>();
        await Navigation.PushAsync(page);
    }

    public async Task PopAsync()
    {
        await Navigation.PopAsync();
    }
}
