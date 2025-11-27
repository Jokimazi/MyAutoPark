using MyAutoPark.ViewModels;

namespace MyAutoPark.Views;

public partial class BrandsPage : ContentPage
{
    public BrandsPage()
    {
        InitializeComponent();
        BindingContext = new BrandViewModel();
    }
}