namespace Taller.Domain.Dtos;

public record MotorBikeDtos(
    int Id,
    string License,
    string Brand,
    string Model,
    string Service,
    string State
    );

public record CreateMotorcycleService(
    string License,
    string Brand,
    string Model,
    string Service,
    string State
    );