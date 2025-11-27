using MyAutoPark.Models;
using MyAutoPark.Services;
using System.Collections.ObjectModel;

namespace MyAutoPark.ViewModels;

public class ModelViewModel : BaseViewModel
{
    public ObservableCollection<CarModel> Models { get; } = new();
    public ObservableCollection<CarBrand> Brands { get; } = new();
    public List<CarStatus> Statuses { get; } = Enum.GetValues<CarStatus>().ToList();

    public int ViewMode { get; set; } = 0;
    public CarModel? SelectedModel { get; set; }

    private CarModel? editing;

    // Поля формы — все с OnPropertyChanged
    private string _editName = "";
    public string EditName
    {
        get => _editName;
        set { _editName = value; OnPropertyChanged(); }
    }

    private CarBrand? _editBrand;
    public CarBrand? EditBrand
    {
        get => _editBrand;
        set { _editBrand = value; OnPropertyChanged(); OnPropertyChanged(nameof(EditBrandCountry)); }
    }

    public string EditBrandCountry => EditBrand?.Country ?? "—";

    private int _editYear = DateTime.Now.Year;
    public int EditYear
    {
        get => _editYear;
        set { _editYear = value; OnPropertyChanged(); }
    }

    private int _editGeneration = 1;
    public int EditGeneration
    {
        get => _editGeneration;
        set { _editGeneration = value; OnPropertyChanged(); }
    }

    private CarStatus _editStatus = CarStatus.НаХоду;
    public CarStatus EditStatus
    {
        get => _editStatus;
        set { _editStatus = value; OnPropertyChanged(); }
    }

    private bool _editInUse = true;
    public bool EditInUse
    {
        get => _editInUse;
        set { _editInUse = value; OnPropertyChanged(); }
    }

    public bool IsEditing => editing != null;

    public Command AddCommand { get; }
    public Command EditCommand { get; }
    public Command DeleteCommand { get; }
    public Command SaveCommand { get; }
    public Command CancelCommand { get; }
    public Command ChangeViewCommand { get; }

    public ModelViewModel()
    {
        LoadData();

        AddCommand = new Command(StartAdd);
        EditCommand = new Command<CarModel>(StartEdit);
        SaveCommand = new Command(Save, () => IsEditing);
        CancelCommand = new Command(Cancel, () => IsEditing);
        DeleteCommand = new Command(Delete, () => SelectedModel != null);
        ChangeViewCommand = new Command(() =>
        {
            ViewMode = (ViewMode + 1) % 2; // ← теперь только 0 и 1 (ListView и CollectionView)
            OnPropertyChanged(nameof(ViewMode));
        });
    }

    void LoadData()
    {
        Models.Clear();
        Brands.Clear();
        foreach (var b in FakeDatabase.Brands.OrderBy(x => x.Name)) Brands.Add(b);
        foreach (var m in FakeDatabase.Models)
        {
            // ГАРАНТИРУЕМ, что Brand не null — это убивает NullReference в CarouselView
            if (m.Brand == null)
                m.Brand = FakeDatabase.Brands.FirstOrDefault(x => x.Id == m.BrandId);
            Models.Add(m);
        }

        if (EditBrand == null && Brands.Any())
            EditBrand = Brands.First();
    }

    void StartAdd()
    {
        editing = new CarModel { Id = FakeDatabase.NextModelId() };
        EditName = "";
        EditYear = DateTime.Now.Year;
        EditGeneration = 1;
        EditStatus = CarStatus.НаХоду;
        EditInUse = true;
        EditBrand = Brands.FirstOrDefault();
        RefreshForm();
    }

    void StartEdit(CarModel? m)
    {
        if (m == null) return;

        editing = new CarModel
        {
            Id = m.Id,
            Name = m.Name,
            BrandId = m.BrandId,
            Brand = m.Brand,
            ReleaseYear = m.ReleaseYear,
            Generation = m.Generation,
            Status = m.Status,
            IsInUse = m.IsInUse
        };

        EditName = m.Name;
        EditBrand = Brands.FirstOrDefault(b => b.Id == m.BrandId) ?? Brands.FirstOrDefault();
        EditYear = m.ReleaseYear;
        EditGeneration = m.Generation;
        EditStatus = m.Status;
        EditInUse = m.IsInUse;
        RefreshForm();
    }

    void Save()
    {
        if (editing == null || string.IsNullOrWhiteSpace(EditName) || EditBrand == null) return;

        var newModel = new CarModel
        {
            Id = editing.Id,
            Name = EditName.Trim(),
            BrandId = EditBrand.Id,
            Brand = EditBrand,
            ReleaseYear = EditYear,
            Generation = EditGeneration,
            Status = EditStatus,
            IsInUse = EditInUse
        };

        var existing = FakeDatabase.Models.FirstOrDefault(x => x.Id == editing.Id);
        if (existing != null)
            FakeDatabase.Models[FakeDatabase.Models.IndexOf(existing)] = newModel;
        else
            FakeDatabase.Models.Add(newModel);

        editing = null;
        LoadData();
        RefreshForm();
    }

    void Cancel()
    {
        editing = null;
        RefreshForm();
    }

    void Delete()
    {
        if (SelectedModel != null)
        {
            FakeDatabase.Models.Remove(SelectedModel);
            LoadData();
        }
    }

    void RefreshForm()
    {
        OnPropertyChanged(nameof(IsEditing));
        // Больше ничего не нужно — все свойства уже с OnPropertyChanged
    }
}