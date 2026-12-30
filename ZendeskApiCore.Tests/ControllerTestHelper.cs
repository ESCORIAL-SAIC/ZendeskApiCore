using AutoMapper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ZendeskApiCore.Models;

namespace ZendeskApiCore.Tests;

/// <summary>
/// BD SQLite en memoria (nunca toca PostgreSQL) con solo las tablas que usan los tests.
/// </summary>
public sealed class BdMemoria : IDisposable
{
    private readonly SqliteConnection _conexion = new("DataSource=:memory:");

    public BdMemoria()
    {
        _conexion.Open();
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE problemageneral (id TEXT NOT NULL PRIMARY KEY, codigo TEXT NOT NULL, nombre TEXT NOT NULL);
            CREATE TABLE reclamowebzendesk (id INTEGER NOT NULL PRIMARY KEY, apynom, dni, direccion, entre_calles,
                localidad_id, codpostal, mail, telefonos, tecnico_tipo_id, tecnico_id, producto_tipo_id, producto_id,
                created_at, user_created, garantia, casavendedora, cargado, fechahora_ingreso_pagina,
                fechahora_ingreso_calipso, numeroreclamo, telefono2, fecha_compra, observaciones, provincia_id);
            CREATE TABLE items_reclamowebzendesk (id INTEGER PRIMARY KEY, serie, articulo_id, descripcion, problema,
                reclamo_id TEXT, problemageneral_id);
            CREATE TABLE adjuntoreclamo (id INTEGER PRIMARY KEY AUTOINCREMENT, reclamo_id INTEGER NOT NULL,
                nombre_original TEXT NOT NULL, ruta TEXT NOT NULL, mime TEXT NOT NULL, tamano INTEGER NOT NULL,
                fecha TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP);
            """;
        cmd.ExecuteNonQuery();
    }

    public ESCORIALContext Contexto() =>
        new(new DbContextOptionsBuilder<ESCORIALContext>().UseSqlite(_conexion).Options);

    public void Ejecutar(string sql)
    {
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    public static IMapper Mapper() =>
        new MapperConfiguration(c => c.AddProfile<MappingProfile>()).CreateMapper();

    public void Dispose() => _conexion.Dispose();
}
