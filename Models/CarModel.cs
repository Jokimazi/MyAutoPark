namespace MyAutoPark.Models;

public enum CarStatus { НаХоду, ВРемонте, Сломано }

public partial class CarModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int BrandId { get; set; }
    public CarBrand? Brand { get; set; }
    public int ReleaseYear { get; set; } = 2020;
    public int Generation { get; set; } = 1;
    public CarStatus Status { get; set; } = CarStatus.НаХоду;
    public bool IsInUse { get; set; } = true;

    public override string ToString() => $"{Brand?.Name} {Name} ({ReleaseYear})";
}