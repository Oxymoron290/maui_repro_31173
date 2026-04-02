using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiStaleUiRepro.Services;

namespace MauiStaleUiRepro.ViewModels;

public partial class PageBViewModel : ObservableObject
{
    private readonly SharedDataService _dataService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private int currentCount;

    [ObservableProperty]
    private string statusMessage = "Tap the button to change data, then go back to PageA.";

    public PageBViewModel(SharedDataService dataService, INavigationService navigationService)
    {
        _dataService = dataService;
        _navigationService = navigationService;
        CurrentCount = _dataService.VisitCount;
    }

    [RelayCommand]
    private void IncrementAndModifyData()
    {
        _dataService.IncrementFromPageB();
        CurrentCount = _dataService.VisitCount;
        StatusMessage = $"Data updated! Counter is now {CurrentCount}.\nNow press Back to see the stale UI flash on PageA.";
    }

    [RelayCommand]
    private async Task GoBack()
    {
        await _navigationService.PopAsync();
    }
}
