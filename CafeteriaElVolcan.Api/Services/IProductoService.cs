using CafeteriaElVolcan.Api.Dtos;
using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Services;

public interface IProductoService
{
    public List<Producto> ObtenerTodos(TipoCategoria? categoria, bool? soloDisponibles);
    public Producto? ObtenerPorId(int id);
    public Producto Crear(CrearProductoDto dto);
    public void Actualizar(Producto producto);
    public bool Eliminar(int id);    
}