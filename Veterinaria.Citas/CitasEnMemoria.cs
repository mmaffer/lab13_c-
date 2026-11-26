namespace Veterinaria.Citas;

/// <summary>Datos en memoria (sin base de datos). Los IdMascota coinciden con los de la API de la S14.</summary>
public static class CitasEnMemoria
{
    public static readonly IReadOnlyList<Cita> Lista =
    [
        new(1, 1, "Firulais", new DateTime(2026, 12, 1, 9, 0, 0),   "Vacuna antirrabica",          "Dra. Paredes", "Programada"),
        new(2, 2, "Mishi",    new DateTime(2026, 12, 1, 10, 30, 0), "Control de peso",             "Dr. Salinas",  "Programada"),
        new(3, 3, "Rocky",    new DateTime(2026, 11, 20, 16, 0, 0), "Desparasitacion",             "Dra. Paredes", "Atendida"),
        new(4, 4, "Luna",     new DateTime(2026, 11, 22, 11, 0, 0), "Revision dermatologica",      "Dr. Salinas",  "Atendida"),
        new(5, 5, "Toby",     new DateTime(2026, 12, 3, 15, 30, 0), "Limpieza dental",             "Dra. Paredes", "Programada"),
        new(6, 6, "Nala",     new DateTime(2026, 11, 25, 9, 30, 0), "Cojera en pata trasera",      "Dr. Salinas",  "Cancelada"),
        new(7, 1, "Firulais", new DateTime(2026, 12, 10, 17, 0, 0), "Control post vacuna",         "Dra. Paredes", "Programada"),
        new(8, 8, "Copito",   new DateTime(2026, 12, 4, 12, 0, 0),  "Corte de unas y chequeo",     "Dr. Salinas",  "Programada")
    ];
}
