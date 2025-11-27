using MyAutoPark.Models;

namespace MyAutoPark.Services;

public static class FakeDatabase
{
    public static List<CarBrand> Brands { get; } = new();
    public static List<CarModel> Models { get; } = new();

    static FakeDatabase()
    {
        var t = new CarBrand { Id = 1, Name = "Toyota", Country = "Япония" };
        var b = new CarBrand { Id = 2, Name = "BMW", Country = "Германия" };
        var l = new CarBrand { Id = 3, Name = "Lada", Country = "Россия" };
        Brands.AddRange([t, b, l]);

        Models.AddRange([
            new CarModel { Id = 1, Name = "Camry", BrandId = 1, Brand = t, ReleaseYear = 2020, Generation = 8 },
            new CarModel { Id = 2, Name = "X5", BrandId = 2, Brand = b, ReleaseYear = 2023, Generation = 4, Status = CarStatus.ВРемонте },
            new CarModel { Id = 3, Name = "Vesta", BrandId = 3, Brand = l, ReleaseYear = 2022 }
        ]);
    }

    private static int brandId = 4;
    private static int modelId = 4;
    public static int NextBrandId() => brandId++;
    public static int NextModelId() => modelId++;
}