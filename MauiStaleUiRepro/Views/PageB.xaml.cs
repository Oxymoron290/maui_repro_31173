using MauiStaleUiRepro.ViewModels;

namespace MauiStaleUiRepro.Views;

public partial class PageB : ContentPage
{
    public PageB(PageBViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
