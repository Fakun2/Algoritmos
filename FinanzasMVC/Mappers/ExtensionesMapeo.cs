using FinanzasMVC.DTOs;
using FinanzasMVC.Models;

namespace FinanzasMVC.Mappers;

public static class ExtensionesMapeo
{
    public static GastoDto ADto(this Gasto gasto)
    {
        return new GastoDto
        {
            Id = gasto.Id,
            Descripcion = gasto.Descripcion,
            Monto = gasto.Monto,
            Fecha = gasto.Fecha,
            CategoriaId = gasto.CategoriaId,
            NombreCategoria = gasto.Categoria?.Nombre
        };
    }

    public static Gasto AEntidad(this GastoDto dto)
    {
        return new Gasto
        {
            Id = dto.Id,
            Descripcion = dto.Descripcion,
            Monto = dto.Monto,
            Fecha = dto.Fecha,
            CategoriaId = dto.CategoriaId
        };
    }

    public static IngresoDto ADto(this Ingreso ingreso)
    {
        return new IngresoDto
        {
            Id = ingreso.Id,
            Descripcion = ingreso.Descripcion,
            Monto = ingreso.Monto,
            Fecha = ingreso.Fecha
        };
    }

    public static Ingreso AEntidad(this IngresoDto dto)
    {
        return new Ingreso
        {
            Id = dto.Id,
            Descripcion = dto.Descripcion,
            Monto = dto.Monto,
            Fecha = dto.Fecha
        };
    }

    public static CategoriaDto ADto(this Categoria categoria)
    {
        return new CategoriaDto
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre
        };
    }

    public static Categoria AEntidad(this CategoriaDto dto)
    {
        return new Categoria
        {
            Id = dto.Id,
            Nombre = dto.Nombre
        };
    }
}
