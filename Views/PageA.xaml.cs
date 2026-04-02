using MauiStaleUiRepro.ViewModels;

namespace MauiStaleUiRepro.Views;

public partial class PageA : ContentPage
{
    private readonly PageAViewModel _viewModel;

    public PageA(PageAViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.OnAppearingAsync();
    }
}
