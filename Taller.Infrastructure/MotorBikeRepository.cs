using Dapper;
using Microsoft.Data.Sqlite;
using Taller.Application.Interfaces;
using Taller.Domain.Entities;

namespace Taller.Infrastructure.Repositories;

public class MotorBikeRepository : IMotorBike
{
    private readonly string _connectionString;

    public MotorBikeRepository(string connectionString)
    {
        _connectionString = connectionString;
        InicializarBaseDeDatos();
    }

    private void InicializarBaseDeDatos()
    {
        using var conexion = new SqliteConnection(_connectionString);
        conexion.Execute("""
            CREATE TABLE IF NOT EXISTS MotorBikes (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Placa TEXT NOT NULL,
                Marca TEXT NOT NULL,
                Modelo TEXT NOT NULL,
                Servicio TEXT NOT NULL,
                Estado TEXT NOT NULL
            );
            """);
    }

    public async Task<IEnumerable<MotorBike>> GetAllAsync()
    {
        using var conexion = new SqliteConnection(_connectionString);
        const string sql = "SELECT Id, Placa, Marca, Modelo, Servicio, Estado FROM MotorBikes ORDER BY Id DESC";
        return await conexion.QueryAsync<MotorBike>(sql);
    }

    public async Task<MotorBike?> GetByIdAsync(int id)
    {
        using var conexion = new SqliteConnection(_connectionString);
        const string sql = "SELECT Id, Placa, Marca, Modelo, Servicio, Estado FROM MotorBikes WHERE Id = @Id";
        return await conexion.QueryFirstOrDefaultAsync<MotorBike>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(MotorBike motorBike)
    {
        using var conexion = new SqliteConnection(_connectionString);
        const string sql = """
            INSERT INTO MotorBikes (Placa, Marca, Modelo, Servicio, Estado)
            VALUES (@Placa, @Marca, @Modelo, @Servicio, @Estado);
            SELECT last_insert_rowid();
            """;
        return await conexion.ExecuteScalarAsync<int>(sql, motorBike);
    }

    public async Task<int> UpdateAsync(MotorBike motorBike)
    {
        using var conexion = new SqliteConnection(_connectionString);
        const string sql = """
            UPDATE MotorBikes
            SET Placa = @Placa,
                Marca = @Marca,
                Modelo = @Modelo,
                Servicio = @Servicio,
                Estado = @Estado
            WHERE Id = @Id;
            """;
        return await conexion.ExecuteAsync(sql, motorBike);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conexion = new SqliteConnection(_connectionString);
        const string sql = "DELETE FROM MotorBikes WHERE Id = @Id;";
        var filas = await conexion.ExecuteAsync(sql, new { Id = id });
        return filas > 0;
    }

    public Task<IEnumerable<MotorBike>> ObtenerTodosAsync()
    {
        throw new NotImplementedException();
    }

    public Task<MotorBike?> GetForId(int id)
    {
        throw new NotImplementedException();
    }

    public Task<int> CreateAsync(MotorBike motorbike)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateAsync(MotorBike motorBike)
    {
        throw new NotImplementedException();
    }
}
