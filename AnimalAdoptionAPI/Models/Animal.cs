namespace AnimalAdoptionAPI.Models;

public class Animal
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
    public int Edad { get; set; }
    public string EstadoDeSalud { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool Disponible { get; set; } = true;
    public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;
}
