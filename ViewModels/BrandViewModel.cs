using MyAutoPark.Models;
using MyAutoPark.Services;
using System.Collections.ObjectModel;

namespace MyAutoPark.ViewModels;

public class BrandViewModel : BaseViewModel
{
    public ObservableCollection<CarBrand> Brands { get; } = new();
    public CarBrand? SelectedBrand { get; set; }

    private CarBrand? editing;
    public string EditName { get; set; } = "";
    public string EditCountry { get; set; } = "";
    public bool IsEditing => editing != null;

    public Command AddCommand { get; }
    public Command EditCommand { get; }
    public Command DeleteCommand { get; }
    public Command SaveCommand { get; }
    public Command CancelCommand { get; }

    public BrandViewModel()
    {
        Load();
        AddCommand = new Command(() => { editing = new() { Id = FakeDatabase.NextBrandId() }; Refresh(); });
        EditCommand = new Command<CarBrand>(b => { if (b != null) { editing = new() { Id = b.Id, Name = b.Name, Country = b.Country }; EditName = b.Name; EditCountry = b.Country; Refresh(); } });
        SaveCommand = new Command(Save);
        CancelCommand = new Command(() => { editing = null; Refresh(); });
        DeleteCommand = new Command(Delete, () => SelectedBrand != null && !FakeDatabase.Models.Any(m => m.BrandId == SelectedBrand.Id));
    }

    void Load()
    {
        Brands.Clear();
        foreach (var b in FakeDatabase.Brands.OrderBy(x => x.Name)) Brands.Add(b);
    }

    void Save()
    {
        if (editing == null || string.IsNullOrWhiteSpace(EditName)) return;
        var existing = FakeDatabase.Brands.FirstOrDefault(x => x.Id == editing.Id);
        if (existing != null)
        {
            existing.Name = EditName.Trim();
            existing.Country = EditCountry.Trim();
        }
        else
        {
            FakeDatabase.Brands.Add(new() { Id = editing.Id, Name = EditName.Trim(), Country = EditCountry.Trim() });
        }
        editing = null;
        Load();
        Refresh();
    }

    void Delete()
    {
        if (SelectedBrand != null) FakeDatabase.Brands.Remove(SelectedBrand);
        Load();
    }

    void Refresh()
    {
        OnPropertyChanged(nameof(EditName));
        OnPropertyChanged(nameof(EditCountry));
        OnPropertyChanged(nameof(IsEditing));
    }
}