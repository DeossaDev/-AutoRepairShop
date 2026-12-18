namespace Taller.Domain.Entities;

//Creamos la entidad y sus propiedades

public class MotorBike
{
    public int Id { get; set; }

    public string License { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string Service { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

}