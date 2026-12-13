using Microsoft.AspNetCore.Mvc;
using Server.Models;
using Server.Services;

namespace Server.Controllers;

[ApiController]
[Route("api/plants")]
public class PlantsController(PlantStore plantStore) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Plant>>> GetAll(CancellationToken cancellationToken)
    {
        var plants = await plantStore.GetAllAsync(cancellationToken);
        var sortedPlants = plants
            .OrderBy(plant => plant.WateringDate ?? DateTime.MaxValue)
            .ToArray();

        return Ok(sortedPlants);
    }

    [HttpPost]
    public async Task<ActionResult<Plant>> Create(Plant plant, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(plant.Name))
        {
            ModelState.AddModelError(nameof(plant.Name), "Назва рослини обов’язкова.");
            return ValidationProblem(ModelState);
        }

        if (plant.Name.Length > 100)
        {
            ModelState.AddModelError(nameof(plant.Name), "Назва рослини не може перевищувати 100 символів.");
            return ValidationProblem(ModelState);
        }

        if (plant.Notes?.Length > 500)
        {
            ModelState.AddModelError(nameof(plant.Notes), "Нотатки не можуть перевищувати 500 символів.");
            return ValidationProblem(ModelState);
        }

        if (plant.WateringDate is { } wateringDate && wateringDate.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(plant.WateringDate), "Дата поливу не може бути в майбутньому.");
            return ValidationProblem(ModelState);
        }

        var newPlant = new Plant
        {
            Id = Guid.NewGuid(),
            Name = plant.Name.Trim(),
            Species = plant.Species?.Trim() ?? plant.Species,
            WateringDate = plant.WateringDate,
            Notes = plant.Notes?.Trim() ?? plant.Notes
        };

        await plantStore.AddAsync(newPlant, cancellationToken);
        return CreatedAtAction(nameof(GetAll), value: newPlant);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Plant>> Update(Guid id, Plant plant, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(plant.Name))
        {
            ModelState.AddModelError(nameof(plant.Name), "Назва рослини обов’язкова.");
            return ValidationProblem(ModelState);
        }

        if (plant.Name.Length > 100)
        {
            ModelState.AddModelError(nameof(plant.Name), "Назва рослини не може перевищувати 100 символів.");
            return ValidationProblem(ModelState);
        }

        if (plant.Notes?.Length > 500)
        {
            ModelState.AddModelError(nameof(plant.Notes), "Нотатки не можуть перевищувати 500 символів.");
            return ValidationProblem(ModelState);
        }

        if (plant.WateringDate is { } wateringDate && wateringDate.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(plant.WateringDate), "Дата поливу не може бути в майбутньому.");
            return ValidationProblem(ModelState);
        }

        var updatedPlant = new Plant
        {
            Id = id,
            Name = plant.Name.Trim(),
            Species = plant.Species?.Trim() ?? plant.Species,
            WateringDate = plant.WateringDate,
            Notes = plant.Notes?.Trim() ?? plant.Notes
        };

        if (!await plantStore.UpdateAsync(updatedPlant, cancellationToken))
        {
            return NotFound();
        }

        return Ok(updatedPlant);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!await plantStore.DeleteAsync(id, cancellationToken))
        {
            return NotFound();
        }

        return NoContent();
    }
}
