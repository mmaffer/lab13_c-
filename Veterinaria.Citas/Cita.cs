namespace Veterinaria.Citas;

/// <summary>Cita de atencion de una mascota. Clase propia: no se comparte con la API de la S14.</summary>
public record Cita(
    int IdCita,
    int IdMascota,
    string Mascota,
    DateTime FechaHora,
    string Motivo,
    string Veterinario,
    string Estado);
