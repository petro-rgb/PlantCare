using Server.Models;
using Server.Services;

namespace Server.Tests;

public class PlantTests
{
    [Fact]
    public void IsValid_ReturnsTrue_WhenWateringDateIsToday()
    {
        // Arrange
        var plant = new Plant
        {
            Name = "Monstera",
            WateringDate = DateTime.Today
        };

        // Act
        var isValid = PlantValidator.IsValid(plant, out var errors);

        // Assert
        Assert.True(isValid);
        Assert.Empty(errors);
    }

    [Fact]
    public void IsValid_ReturnsTrue_WhenWateringDateIsInThePast()
    {
        // Arrange
        var plant = new Plant
        {
            Name = "Monstera",
            WateringDate = DateTime.Today.AddDays(-5)
        };

        // Act
        var isValid = PlantValidator.IsValid(plant, out var errors);

        // Assert
        Assert.True(isValid);
        Assert.Empty(errors);
    }

    [Fact]
    public void IsValid_ReturnsFalse_WhenNameIsEmptyOrWhitespace()
    {
        // Arrange
        var plants = new[]
        {
            new Plant { Name = string.Empty },
            new Plant { Name = "   " }
        };

        // Act
        var results = plants
            .Select(plant => PlantValidator.IsValid(plant, out _))
            .ToArray();

        // Assert
        Assert.Equal(new[] { false, false }, results);
    }

    [Fact]
    public void IsValid_ReturnsFalse_WhenWateringDateIsTomorrow()
    {
        // Arrange
        var plant = new Plant
        {
            Name = "Monstera",
            WateringDate = DateTime.Today.AddDays(1)
        };

        // Act
        var isValid = PlantValidator.IsValid(plant, out var errors);

        // Assert
        Assert.False(isValid);
        Assert.Contains(nameof(Plant.WateringDate), errors.Keys);
    }

    [Fact]
    public void SortByWateringDate_PutsOldestWateringDateFirst()
    {
        // Arrange
        var today = new Plant { Name = "Today", WateringDate = DateTime.Today };
        var tenDaysAgo = new Plant { Name = "Oldest", WateringDate = DateTime.Today.AddDays(-10) };
        var threeDaysAgo = new Plant { Name = "Recent", WateringDate = DateTime.Today.AddDays(-3) };
        var plants = new[] { today, threeDaysAgo, tenDaysAgo };

        // Act
        var sortedPlants = PlantValidator.SortByWateringDate(plants);

        // Assert
        Assert.Same(tenDaysAgo, sortedPlants[0]);
    }
}
