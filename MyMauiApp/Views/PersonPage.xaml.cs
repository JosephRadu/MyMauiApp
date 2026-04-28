using MyMauiApp.ViewModels;

namespace MyMauiApp.Views;

public partial class PersonPage : ContentPage
{
    public PersonPage()
    {
        InitializeComponent();
        BindingContext = new PersonPageViewModel();
    }
}