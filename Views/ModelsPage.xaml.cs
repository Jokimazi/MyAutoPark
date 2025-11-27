using MyAutoPark.ViewModels;

namespace MyAutoPark.Views;

public partial class ModelsPage : ContentPage
{
    public ModelsPage()
    {
        InitializeComponent();
        BindingContext = new ModelViewModel();
    }
}