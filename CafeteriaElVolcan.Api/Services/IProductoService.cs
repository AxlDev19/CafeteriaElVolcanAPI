using CafeteriaElVolcan.Api.Dtos;
using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Services;

public interface IProductoService
{
    public List<ProductoDto> ObtenerTodos(TipoCategoria? categoria, bool? soloDisponibles);
    public ProductoDto? ObtenerPorId(int id);
    public ProductoDto Crear(CrearProductoDto dto);
    public void Actualizar(int id, ActualizarProductoDto dto);
    public void Eliminar(int id);    
}