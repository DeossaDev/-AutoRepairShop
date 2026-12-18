using Taller.Domain.Entities;
namespace Taller.Application.Interfaces;

public interface IMotorBike
{
    Task<IEnumerable<MotorBike>> ObtenerTodosAsync();
    Task<MotorBike?> GetForId(int id);
    Task<int> CreateAsync(MotorBike motorbike);
    //Tipo de de datos -- Nombre de variable para acceder a sus metodos
    Task<bool> UpdateAsync(MotorBike motorBike);
    Task<bool> DeleteAsync(int id);


}