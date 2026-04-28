using AnimalAdoptionAPI.Models;

namespace AnimalAdoptionAPI.Data;

public static class AnimalStore
{
    public static List<Animal> Animales { get; } = new()
    {
        new Animal
        {
            Id = 1,
            Nombre = "Luna",
            Especie = "Perro",
            Edad = 3,
            EstadoDeSalud = "Excelente",
            Descripcion = "Luna es una perra mestiza muy cariñosa y juguetona. Se lleva bien con niños.",
            Disponible = true,
            FechaIngreso = new DateTime(2024, 11, 15)
        },
        new Animal
        {
            Id = 2,
            Nombre = "Milo",
            Especie = "Gato",
            Edad = 2,
            EstadoDeSalud = "Buena",
            Descripcion = "Milo es un gato tranquilo, ideal para apartamentos. Le encanta dormir al sol.",
            Disponible = true,
            FechaIngreso = new DateTime(2024, 12, 01)
        },
        new Animal
        {
            Id = 3,
            Nombre = "Rocky",
            Especie = "Perro",
            Edad = 5,
            EstadoDeSalud = "En tratamiento",
            Descripcion = "Rocky está recuperándose de una pequeña cirugía. Pronto estará listo para adopción.",
            Disponible = false,
            FechaIngreso = new DateTime(2024, 10, 20)
        },
        new Animal
        {
            Id = 4,
            Nombre = "Cleo",
            Especie = "Conejo",
            Edad = 1,
            EstadoDeSalud = "Excelente",
            Descripcion = "Cleo es una conejita blanca muy curiosa. Perfecta para familias con espacio.",
            Disponible = true,
            FechaIngreso = new DateTime(2025, 01, 10)
        },
        new Animal
        {
            Id = 5,
            Nombre = "Max",
            Especie = "Perro",
            Edad = 7,
            EstadoDeSalud = "Buena",
            Descripcion = "Max es un perro adulto muy leal. Busca un hogar tranquilo donde pasar sus años dorados.",
            Disponible = true,
            FechaIngreso = new DateTime(2024, 09, 05)
        }
    };

    private static int _nextId = 6;

    public static Animal? GetById(int id) => Animales.FirstOrDefault(a => a.Id == id);

    public static Animal Add(Animal animal)
    {
        animal.Id = _nextId++;
        animal.FechaIngreso = DateTime.UtcNow;
        Animales.Add(animal);
        return animal;
    }

    public static bool Update(int id, Animal updated)
    {
        var existing = GetById(id);
        if (existing == null) return false;

        existing.Nombre = updated.Nombre;
        existing.Especie = updated.Especie;
        existing.Edad = updated.Edad;
        existing.EstadoDeSalud = updated.EstadoDeSalud;
        existing.Descripcion = updated.Descripcion;
        existing.Disponible = updated.Disponible;
        return true;
    }

    public static bool Delete(int id)
    {
        var animal = GetById(id);
        if (animal == null) return false;
        Animales.Remove(animal);
        return true;
    }
}
