namespace MyAutoPark.ViewModels;

public class MainViewModel : BaseViewModel
{
    public Command GoToBrands => new(async () => await Shell.Current.GoToAsync("//brands"));
    public Command GoToModels => new(async () => await Shell.Current.GoToAsync("//models"));
}