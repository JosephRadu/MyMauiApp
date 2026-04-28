using MyMauiApp.ViewModels;

namespace MyMauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
        BindingContext = new MainPageViewModel();
	}
}
