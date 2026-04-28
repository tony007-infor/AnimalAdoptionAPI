using Microsoft.AspNetCore.Mvc;
using AnimalAdoptionAPI.Data;
using AnimalAdoptionAPI.Models;

namespace AnimalAdoptionAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AnimalesController : ControllerBase
{
    private readonly ILogger<AnimalesController> _logger;

    public AnimalesController(ILogger<AnimalesController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todos los animales registrados en el sistema.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Animal>> GetAll()
    {
        _logger.LogInformation("Consultando todos los animales.");
        return Ok(AnimalStore.Animales);
    }

    /// <summary>
    /// Obtiene únicamente los animales disponibles para adopción.
    /// </summary>
    [HttpGet("disponibles")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Animal>> GetDisponibles()
    {
        var disponibles = AnimalStore.Animales.Where(a => a.Disponible).ToList();
        _logger.LogInformation("Consultando animales disponibles. Total: {Count}", disponibles.Count);
        return Ok(disponibles);
    }

    /// <summary>
    /// Obtiene un animal por su ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Animal> GetById(int id)
    {
        var animal = AnimalStore.GetById(id);
        if (animal == null)
        {
            _logger.LogWarning("Animal con ID {Id} no encontrado.", id);
            return NotFound(new { mensaje = $"No se encontró ningún animal con ID {id}." });
        }
        return Ok(animal);
    }

    /// <summary>
    /// Filtra animales por especie.
    /// </summary>
    [HttpGet("especie/{especie}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Animal>> GetByEspecie(string especie)
    {
        var animales = AnimalStore.Animales
            .Where(a => a.Especie.Equals(especie, StringComparison.OrdinalIgnoreCase))
            .ToList();
        return Ok(animales);
    }

    /// <summary>
    /// Registra un nuevo animal en el sistema.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Animal> Create([FromBody] Animal animal)
    {
        if (string.IsNullOrWhiteSpace(animal.Nombre))
            return BadRequest(new { mensaje = "El nombre del animal es obligatorio." });

        if (string.IsNullOrWhiteSpace(animal.Especie))
            return BadRequest(new { mensaje = "La especie del animal es obligatoria." });

        var creado = AnimalStore.Add(animal);
        _logger.LogInformation("Nuevo animal registrado: {Nombre} ({Especie})", creado.Nombre, creado.Especie);

        return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
    }

    /// <summary>
    /// Actualiza los datos de un animal existente.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Animal> Update(int id, [FromBody] Animal animal)
    {
        var actualizado = AnimalStore.Update(id, animal);
        if (!actualizado)
            return NotFound(new { mensaje = $"No se encontró ningún animal con ID {id}." });

        _logger.LogInformation("Animal con ID {Id} actualizado.", id);
        return Ok(AnimalStore.GetById(id));
    }

    /// <summary>
    /// Elimina un animal del sistema.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Delete(int id)
    {
        var eliminado = AnimalStore.Delete(id);
        if (!eliminado)
            return NotFound(new { mensaje = $"No se encontró ningún animal con ID {id}." });

        _logger.LogInformation("Animal con ID {Id} eliminado.", id);
        return NoContent();
    }
}
