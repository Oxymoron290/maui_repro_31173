using MauiStaleUiRepro.Views;

namespace MauiStaleUiRepro;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("PageB", typeof(PageB));
	}
}
