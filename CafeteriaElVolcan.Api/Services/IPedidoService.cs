using CafeteriaElVolcan.Api.Dtos;
using CafeteriaElVolcan.Api.Enums;

namespace CafeteriaElVolcan.Api.Services;

public interface IPedidoService
{
    public List<PedidoDto> ObtenerTodos(EstadoPedido? estado);
    public PedidoDto ObtenerPorId(int id);
    public PedidoDto Crear(CrearPedidoDto dto);
    public void CambiarEstado(int id, CambiarEstadoPedidoDto nuevoEstado);
}