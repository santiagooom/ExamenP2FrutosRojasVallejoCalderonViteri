using Microsoft.Extensions.DependencyInjection;

namespace ExamenP2FrutosRojasVallejoCalderonViteri;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
        UserAppTheme = AppTheme.Light;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new MainPage()) { Title = "Catálogo Mágico", Width = 760, Height = 680, MinimumWidth = 380, MinimumHeight = 580 };
	}
}