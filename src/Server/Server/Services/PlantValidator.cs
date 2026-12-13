using Server.Models;

namespace Server.Services;

public static class PlantValidator
{
    public static bool IsValid(Plant plant, out Dictionary<string, string> errors)
    {
        errors = new Dictionary<string, string>();

        if (string.IsNullOrWhiteSpace(plant.Name))
        {
            errors.Add(nameof(plant.Name), "Назва рослини обов’язкова.");
            return false;
        }

        if (plant.Name.Length > 100)
        {
            errors.Add(nameof(plant.Name), "Назва рослини не може перевищувати 100 символів.");
            return false;
        }

        if (plant.Notes?.Length > 500)
        {
            errors.Add(nameof(plant.Notes), "Нотатки не можуть перевищувати 500 символів.");
            return false;
        }

       // if (plant.WateringDate is { } wateringDate && wateringDate.Date > DateTime.Today)
       // {
       //     errors.Add(nameof(plant.WateringDate), "Дата поливу не може бути в майбутньому.");
       //     return false;
       // }

        return true;
    }

    public static IReadOnlyList<Plant> SortByWateringDate(IEnumerable<Plant> plants)
    {
        return plants
            .OrderBy(plant => plant.WateringDate ?? DateTime.MaxValue)
            .ToArray();
    }
}
