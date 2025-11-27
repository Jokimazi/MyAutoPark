using MyAutoPark.ViewModels;

namespace MyAutoPark.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainViewModel();
    }
}