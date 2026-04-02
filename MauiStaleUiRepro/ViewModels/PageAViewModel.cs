using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiStaleUiRepro.Services;
using MauiStaleUiRepro.Views;

namespace MauiStaleUiRepro.ViewModels;

public partial class PageAViewModel : ObservableObject
{
    private readonly SharedDataService _dataService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private int visitCount;

    [ObservableProperty]
    private string lastUpdatedBy = string.Empty;

    [ObservableProperty]
    private string lastUpdatedAt = string.Empty;

    [ObservableProperty]
    private string message = string.Empty;

    [ObservableProperty]
    private string backgroundColorHex = "#FFFFFF";

    public PageAViewModel(SharedDataService dataService, INavigationService navigationService)
    {
        _dataService = dataService;
        _navigationService = navigationService;
        RefreshData();
    }

    public async Task OnAppearingAsync()
    {
        // Simulate real-world async data loading (e.g., API call, database read).
        // This delay makes the stale UI flash much more noticeable on Android
        // because the old native view buffer is displayed during this wait.
        await Task.Delay(300);

        _dataService.RecordPageAAppearing();
        RefreshData();
    }

    private void RefreshData()
    {
        VisitCount = _dataService.VisitCount;
        LastUpdatedBy = _dataService.LastUpdatedBy;
        LastUpdatedAt = _dataService.LastUpdatedAt.ToString("HH:mm:ss.fff");
        Message = _dataService.Message;

        // Alternate background color so the stale-vs-fresh difference is visually obvious
        BackgroundColorHex = VisitCount % 2 == 0 ? "#E8F5E9" : "#FFF3E0";
    }

    [RelayCommand]
    private async Task NavigateToPageB()
    {
        await _navigationService.PushAsync<PageB>();
    }
}
